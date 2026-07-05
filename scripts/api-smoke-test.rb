#!/usr/bin/env ruby

require "date"
require "json"
require "net/http"
require "securerandom"
require "uri"

BASE_URL = ENV.fetch("BASE_URL", "http://127.0.0.1:5080")
DOTNET = ENV.fetch("DOTNET", "dotnet")

class SmokeTest
  attr_reader :passed

  def initialize
    @passed = 0
  end

  def request(method, path, body: nil, expect:)
    uri = URI.join(BASE_URL, path)
    klass = {
      get: Net::HTTP::Get,
      post: Net::HTTP::Post,
      put: Net::HTTP::Put,
      patch: Net::HTTP::Patch,
      delete: Net::HTTP::Delete
    }.fetch(method)
    request = klass.new(uri)
    if body
      request["Content-Type"] = "application/json"
      request.body = JSON.generate(body)
    end
    response = Net::HTTP.start(uri.host, uri.port) { |http| http.request(request) }
    expected = Array(expect)
    unless expected.include?(response.code.to_i)
      raise "#{method.upcase} #{path}: expected #{expected.join("/")}, got #{response.code}: #{response.body}"
    end
    @passed += 1
    print "."
    return nil if response.body.nil? || response.body.empty?
    JSON.parse(response.body)
  rescue JSON::ParserError
    raise "#{method.upcase} #{path}: response was not valid JSON: #{response.body}"
  end

  def assert(message)
    raise message unless yield
    @passed += 1
    print "."
  end
end

def attribute_value(definition, value)
  payload = {
    definitionId: definition.fetch("id"),
    valueString: nil,
    valueNumber: nil,
    valueDecimal: nil,
    valueDate: nil,
    valueBoolean: nil
  }
  case definition.fetch("dataType")
  when "String" then payload[:valueString] = value
  when "Number" then payload[:valueNumber] = 1
  when "Decimal" then payload[:valueDecimal] = 1.25
  when "Date" then payload[:valueDate] = Date.today.iso8601
  when "Boolean" then payload[:valueBoolean] = true
  else
    raise "Smoke test cannot generate a value for #{definition.fetch("dataType")} attribute #{definition.fetch("code")}"
  end
  payload
end

test = SmokeTest.new
suffix = "#{Time.now.utc.strftime("%Y%m%d%H%M%S")}-#{SecureRandom.hex(3)}"

book_type_id = "10000000-0000-0000-0000-000000000001"
category_id = "20000000-0000-0000-0000-000000000001"
language_id = "30000000-0000-0000-0000-000000000001"
branch_id = "60000000-0000-0000-0000-000000000001"
shelf_id = "61000000-0000-0000-0000-000000000001"
condition_id = "50000000-0000-0000-0000-000000000001"
membership_type_id = "71000000-0000-0000-0000-000000000001"
isbn_definition_id = "a0000000-0000-0000-0000-000000000001"
author_definition_id = "a0000000-0000-0000-0000-000000000002"

puts "Running Library Management API smoke test against #{BASE_URL}"

# Item Types: all five routes.
types = test.request(:get, "/api/item-types", expect: 200)
test.assert("Seeded BOOK item type was not returned") { types.any? { |x| x["code"] == "BOOK" } }
new_type = test.request(:post, "/api/item-types", body: {
  code: "SMOKE_#{suffix.gsub("-", "_")}",
  name: "Smoke Type",
  description: "Created by API smoke test"
}, expect: 201)
type_id = new_type.fetch("id")
test.request(:get, "/api/item-types/#{type_id}", expect: 200)
test.request(:put, "/api/item-types/#{type_id}", body: {
  code: new_type.fetch("code"), name: "Updated Smoke Type", description: "Updated"
}, expect: 204)
test.request(:delete, "/api/item-types/#{type_id}", expect: 204)
deactivated_type = test.request(:get, "/api/item-types/#{type_id}", expect: 200)
test.assert("Item type was not soft-deactivated") { deactivated_type["isActive"] == false }

# Attribute definitions.
definitions = test.request(:get, "/api/item-attribute-definitions", expect: 200)
test.assert("Seeded ISBN definition was not returned") do
  definitions.any? { |x| x["id"].casecmp?(isbn_definition_id) }
end
inventory_definition = test.request(:post, "/api/item-attribute-definitions", body: {
  itemTypeId: book_type_id,
  code: "COPY_NOTE_#{suffix.gsub("-", "_")}",
  name: "Copy Note",
  description: "Smoke-test inventory attribute",
  dataType: "String",
  appliesTo: "InventoryItem",
  isRequired: false,
  isSearchable: true,
  isFilterable: false,
  sortOrder: 50
}, expect: 200)

# Catalog Items: all routes and catalog-level attributes.
catalog_body = {
  itemTypeId: book_type_id,
  categoryId: category_id,
  publisherId: nil,
  languageId: language_id,
  title: "Smoke Test Catalog #{suffix}",
  subtitle: "End-to-end verification",
  description: "Disposable assessment verification record",
  imageUrl: nil,
  publishedDate: "2024-01-15",
  isLoanable: true,
  isReferenceOnly: false
}
catalog = test.request(:post, "/api/catalog-items", body: catalog_body, expect: 201)
catalog_id = catalog.fetch("id")
test.request(:get, "/api/catalog-items/#{catalog_id}", expect: 200)
catalog_page = test.request(
  :get, "/api/catalog-items?search=#{URI.encode_www_form_component(suffix)}&page=1&pageSize=10",
  expect: 200
)
test.assert("Created catalog item was not searchable") { catalog_page["totalCount"] >= 1 }
catalog_body[:subtitle] = "Updated verification"
test.request(:put, "/api/catalog-items/#{catalog_id}", body: catalog_body, expect: 204)
test.request(:post, "/api/catalog-items/#{catalog_id}/attributes", body: [
  {
    definitionId: isbn_definition_id, valueString: "978#{Time.now.to_i}",
    valueNumber: nil, valueDecimal: nil, valueDate: nil, valueBoolean: nil
  },
  {
    definitionId: author_definition_id, valueString: "Smoke Test Author",
    valueNumber: nil, valueDecimal: nil, valueDate: nil, valueBoolean: nil
  }
], expect: 204)
catalog_with_attributes = test.request(:get, "/api/catalog-items/#{catalog_id}", expect: 200)
test.assert("Catalog attributes were not saved") { catalog_with_attributes["attributes"].length == 2 }

# Inventory Items: all routes, attributes, transitions, and conflict handling.
barcode = "SMOKE-#{suffix}"
inventory_body = {
  catalogItemId: catalog_id,
  libraryBranchId: branch_id,
  shelfLocationId: shelf_id,
  barcode: barcode,
  serialNumber: nil,
  itemConditionId: condition_id,
  purchaseDate: "2026-01-15",
  purchasePrice: 49.90,
  remarks: "Smoke-test copy"
}
inventory = test.request(:post, "/api/inventory-items", body: inventory_body, expect: 201)
inventory_id = inventory.fetch("id")
test.request(:post, "/api/inventory-items", body: inventory_body, expect: 409)
test.request(:get, "/api/inventory-items/#{inventory_id}", expect: 200)
inventory_page = test.request(
  :get, "/api/inventory-items?search=#{URI.encode_www_form_component(barcode)}",
  expect: 200
)
test.assert("Created inventory item was not searchable") { inventory_page["totalCount"] == 1 }
inventory_update = inventory_body.reject { |key, _| key == :catalogItemId }
inventory_update[:remarks] = "Updated smoke-test copy"
test.request(:put, "/api/inventory-items/#{inventory_id}", body: inventory_update, expect: 204)
required_inventory_definitions = definitions.select do |definition|
  definition["itemTypeId"].casecmp?(book_type_id) &&
    definition["appliesTo"] == "InventoryItem" &&
    definition["isRequired"]
end
inventory_values = required_inventory_definitions
  .map { |definition| attribute_value(definition, "Required smoke value") }
inventory_values << attribute_value(inventory_definition, "Verified copy")
test.request(
  :post, "/api/inventory-items/#{inventory_id}/attributes",
  body: inventory_values, expect: 204
)
test.request(:patch, "/api/inventory-items/#{inventory_id}/status", body: {
  statusCode: "DAMAGED", transactionType: "Damaged",
  remarks: "Smoke damaged transition", changedBy: "smoke-test"
}, expect: 204)
test.request(:patch, "/api/inventory-items/#{inventory_id}/status", body: {
  statusCode: "UNDER_REPAIR", transactionType: "Repair",
  remarks: "Smoke repair transition", changedBy: "smoke-test"
}, expect: 204)
test.request(:patch, "/api/inventory-items/#{inventory_id}/status", body: {
  statusCode: "AVAILABLE", transactionType: "StockAdjustment",
  remarks: "Restore availability for loan test", changedBy: "smoke-test"
}, expect: 204)
transactions = test.request(:get, "/api/inventory-items/#{inventory_id}/transactions", expect: 200)
test.assert("Inventory audit transactions are incomplete") { transactions.length >= 4 }

# Members: validation plus all routes.
joined_date = Date.today
member_body = {
  membershipTypeId: membership_type_id,
  memberNo: "SMOKE-M-#{suffix}",
  firstName: "Smoke",
  lastName: "Member",
  email: "smoke-#{suffix}@example.com",
  phone: "+60123456789",
  address: "Kuala Lumpur",
  joinedDate: joined_date.iso8601,
  expiredDate: (joined_date >> 12).iso8601
}
invalid_member = member_body.merge(memberNo: "INVALID-#{suffix}", email: "not-an-email")
test.request(:post, "/api/members", body: invalid_member, expect: 400)
member = test.request(:post, "/api/members", body: member_body, expect: 201)
member_id = member.fetch("id")
test.request(:get, "/api/members/#{member_id}", expect: 200)
member_page = test.request(
  :get, "/api/members?search=#{URI.encode_www_form_component(member_body[:memberNo])}",
  expect: 200
)
test.assert("Created member was not searchable") { member_page["totalCount"] == 1 }
member_update = member_body.reject { |key, _| [:memberNo, :joinedDate].include?(key) }
member_update[:address] = "Selangor"
test.request(:put, "/api/members/#{member_id}", body: member_update, expect: 204)
test.request(:get, "/api/members/#{SecureRandom.uuid}", expect: 404)

# Reservations: all routes.
reservation = test.request(:post, "/api/reservations", body: {
  catalogItemId: catalog_id, memberId: member_id, remarks: "Smoke reservation"
}, expect: 200)
reservation_id = reservation.fetch("id")
member_reservations = test.request(:get, "/api/reservations/member/#{member_id}", expect: 200)
test.assert("Reservation was not returned for member") do
  member_reservations.any? { |x| x["id"] == reservation_id }
end
test.request(:patch, "/api/reservations/#{reservation_id}/cancel", expect: 204)

# Loans: all routes, concurrency/business rule, overdue, return, and generated fine.
loan = test.request(:post, "/api/loans/borrow", body: {
  memberId: member_id, inventoryItemId: inventory_id,
  remarks: "Smoke loan", performedBy: "smoke-test"
}, expect: 200)
loan_id = loan.fetch("id")
test.request(:post, "/api/loans/borrow", body: {
  memberId: member_id, inventoryItemId: inventory_id,
  remarks: "Duplicate borrow", performedBy: "smoke-test"
}, expect: 422)
test.request(:get, "/api/loans/#{loan_id}", expect: 200)
member_loans = test.request(:get, "/api/loans/member/#{member_id}", expect: 200)
test.assert("Loan was not returned for member") { member_loans.any? { |x| x["id"] == loan_id } }
test.request(:post, "/api/loans/#{loan_id}/renew", body: {
  renewedBy: "smoke-test"
}, expect: 200)

backdated = system(
  { "SMOKE_LOAN_ID" => loan_id },
  DOTNET, "run", "--file", "scripts/BackdateLoan.cs", "--no-launch-profile",
  out: File::NULL
)
raise "Unable to backdate test loan for overdue workflow" unless backdated
overdue = test.request(:get, "/api/loans/overdue", expect: 200)
test.assert("Backdated loan was not reported overdue") { overdue.any? { |x| x["id"] == loan_id } }
returned = test.request(:post, "/api/loans/return", body: {
  loanId: loan_id, outcome: "Normal",
  remarks: "Smoke return", performedBy: "smoke-test"
}, expect: 200)
test.assert("Loan was not returned") { returned["status"] == "RETURNED" }

# Fines: list plus partial and full payment.
fines = test.request(:get, "/api/fines/member/#{member_id}", expect: 200)
fine = fines.find { |x| x["loanId"] == loan_id }
raise "Overdue return did not create a fine" unless fine
fine_id = fine.fetch("id")
outstanding = fine.fetch("outstandingAmount").to_f
partial = (outstanding / 2.0).round(2)
partial = 0.01 if partial <= 0
test.request(:post, "/api/fines/#{fine_id}/pay", body: {
  amount: partial, paymentMethod: "Cash",
  referenceNo: "SMOKE-PARTIAL-#{suffix}", paidBy: "smoke-test"
}, expect: 200)
fines_after_partial = test.request(:get, "/api/fines/member/#{member_id}", expect: 200)
remaining = fines_after_partial.find { |x| x["id"] == fine_id }.fetch("outstandingAmount").to_f
if remaining > 0
  test.request(:post, "/api/fines/#{fine_id}/pay", body: {
    amount: remaining, paymentMethod: "OnlineTransfer",
    referenceNo: "SMOKE-FULL-#{suffix}", paidBy: "smoke-test"
  }, expect: 200)
end
paid_fine = test.request(:get, "/api/fines/member/#{member_id}", expect: 200)
  .find { |x| x["id"] == fine_id }
test.assert("Fine was not fully paid") do
  paid_fine["status"] == "Paid" && paid_fine["outstandingAmount"].to_f.zero?
end

# Soft-delete routes are exercised last so the workflow remains usable.
test.request(:delete, "/api/members/#{member_id}", expect: 204)
test.request(:delete, "/api/catalog-items/#{catalog_id}", expect: 204)

puts
puts "PASS: #{test.passed} HTTP/assertion checks completed across all 36 API operations."
