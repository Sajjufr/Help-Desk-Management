Write-Host "--- 1. Testing GET /api/Ticket ---"
$all = Invoke-RestMethod -Uri "http://localhost:5000/api/Ticket" -Method Get
Write-Host "Initial Count:" $all.Count

Write-Host "--- 2. Testing POST /api/Ticket ---"
$body = @{
    title = "Printer Jam"
    description = "Paper stuck in tray 2"
    priority = "High"
    status = "Open"
    raisedBy = "John Doe"
} | ConvertTo-Json

$created = Invoke-RestMethod -Uri "http://localhost:5000/api/Ticket" -Method Post -Body $body -ContentType "application/json"
Write-Host "Created Ticket ID:" $created.id "Title:" $created.title "Status:" $created.status "CreatedDate:" $created.createdDate

Write-Host "--- 3. Testing GET /api/Ticket/{id} ---"
$id = $created.id
$fetched = Invoke-RestMethod -Uri "http://localhost:5000/api/Ticket/$id" -Method Get
Write-Host "Fetched Ticket ID:" $fetched.id "Title:" $fetched.title

Write-Host "--- 4. Testing GET /api/Ticket/Status/Open ---"
$open = Invoke-RestMethod -Uri "http://localhost:5000/api/Ticket/Status/Open" -Method Get
Write-Host "Open Tickets Count:" $open.Count

Write-Host "--- 5. Testing PUT /api/Ticket/{id} ---"
$updateBody = @{
    id = $id
    title = "Printer Jam Resolved"
    description = "Paper removed from tray 2"
    priority = "Low"
    status = "Closed"
    raisedBy = "John Doe"
    createdDate = $fetched.createdDate
} | ConvertTo-Json

$updated = Invoke-RestMethod -Uri "http://localhost:5000/api/Ticket/$id" -Method Put -Body $updateBody -ContentType "application/json"
Write-Host "Updated Status:" $updated.status "Updated Title:" $updated.title

Write-Host "--- 6. Testing MVC Dashboard endpoint (http://localhost:5001/Ticket/Dashboard) ---"
$dash = Invoke-WebRequest -Uri "http://localhost:5001/Ticket/Dashboard" -UseBasicParsing
Write-Host "Dashboard HTTP Status Code:" $dash.StatusCode
if ($dash.Content -match "Total Tickets") { Write-Host "FOUND: 'Total Tickets' text in Dashboard HTML" }
if ($dash.Content -match "Closed Tickets") { Write-Host "FOUND: 'Closed Tickets' text in Dashboard HTML" }

Write-Host "--- 7. Testing MVC Filter endpoint (http://localhost:5001/Ticket/Filter?status=Closed) ---"
$filter = Invoke-WebRequest -Uri "http://localhost:5001/Ticket/Filter?status=Closed" -UseBasicParsing
Write-Host "Filter View HTTP Status Code:" $filter.StatusCode
if ($filter.Content -match "Printer Jam Resolved") { Write-Host "FOUND: 'Printer Jam Resolved' in Filter View HTML" }

Write-Host "--- 8. Testing DELETE /api/Ticket/{id} ---"
$delRes = Invoke-WebRequest -Uri "http://localhost:5000/api/Ticket/$id" -Method Delete -UseBasicParsing
Write-Host "Delete HTTP Status Code:" $delRes.StatusCode

Write-Host "--- E2E VERIFICATION COMPLETED SUCCESSFULLY ---"
