$ErrorActionPreference = 'Stop'
$base = 'http://localhost:5249/api/v1'
$results = @()

$email = "test$((Get-Random -Maximum 999999))@mail.com"

Invoke-RestMethod -Method Post -Uri "$base/auth/register" -ContentType 'application/json' -Body (@{
    firstName = 'Test'
    lastName = 'User'
    email = $email
    password = 'Test1234A'
} | ConvertTo-Json) | Out-Null
$results += [pscustomobject]@{ Step = 'Register'; Ok = $true; Detail = $email }

$userLogin = Invoke-RestMethod -Method Post -Uri "$base/auth/login" -ContentType 'application/json' -Body (@{
    email = $email
    password = 'Test1234A'
} | ConvertTo-Json)

if (-not $userLogin.accessToken) { throw 'User token alınamadı.' }
$results += [pscustomobject]@{ Step = 'LoginToken'; Ok = $true; Detail = 'ok' }

$adminLogin = Invoke-RestMethod -Method Post -Uri "$base/auth/login" -ContentType 'application/json' -Body (@{
    email = 'admin@ecommerce.com'
    password = 'Admin123!'
} | ConvertTo-Json)

if (-not $adminLogin.accessToken) { throw 'Admin token alınamadı.' }

$userHeaders = @{ Authorization = "Bearer $($userLogin.accessToken)" }
$adminHeaders = @{ Authorization = "Bearer $($adminLogin.accessToken)" }

$categoryName = "TestCat$((Get-Random -Maximum 99999))"
$createdCategory = Invoke-RestMethod -Method Post -Uri "$base/categories" -Headers $adminHeaders -ContentType 'application/json' -Body (@{
    name = $categoryName
    description = 'test kategori'
} | ConvertTo-Json)

if (-not $createdCategory.id) { throw 'Kategori id dönmedi.' }
$results += [pscustomobject]@{ Step = 'AdminCreateCategory'; Ok = $true; Detail = $createdCategory.id }

$productName = "TestProduct$((Get-Random -Maximum 99999))"
$createdProduct = Invoke-RestMethod -Method Post -Uri "$base/products" -Headers $adminHeaders -ContentType 'application/json' -Body (@{
    name = $productName
    description = 'test ürün'
    price = 199.90
    stock = 25
    imageUrl = $null
    categoryId = $createdCategory.id
} | ConvertTo-Json)

if (-not $createdProduct.id) { throw 'Ürün id dönmedi.' }
$results += [pscustomobject]@{ Step = 'CreateProduct'; Ok = $true; Detail = $createdProduct.id }

$productList = Invoke-RestMethod -Method Get -Uri "$base/products?search=$productName&page=1&pageSize=10"
$found = $productList.items | Where-Object { $_.id -eq $createdProduct.id }
if (-not $found) { throw 'Search ile ürün bulunamadı.' }
$results += [pscustomobject]@{ Step = 'ListProductsSearch'; Ok = $true; Detail = 'ok' }

Invoke-RestMethod -Method Post -Uri "$base/cart/items" -Headers $userHeaders -ContentType 'application/json' -Body (@{
    productId = $createdProduct.id
    quantity = 2
} | ConvertTo-Json) | Out-Null
$results += [pscustomobject]@{ Step = 'AddToCart'; Ok = $true; Detail = 'ok' }

$cart = Invoke-RestMethod -Method Get -Uri "$base/cart" -Headers $userHeaders
if (-not $cart.items -or $cart.items.Count -lt 1) { throw 'Sepet boş döndü.' }
$results += [pscustomobject]@{ Step = 'GetCart'; Ok = $true; Detail = $cart.items.Count }

Invoke-RestMethod -Method Post -Uri "$base/orders" -Headers $userHeaders -ContentType 'application/json' -Body (@{
    shippingAddress = 'Istanbul Test Address 123'
} | ConvertTo-Json) | Out-Null
$results += [pscustomobject]@{ Step = 'CreateOrder'; Ok = $true; Detail = 'ok' }

$myOrders = Invoke-RestMethod -Method Get -Uri "$base/orders" -Headers $userHeaders
if (-not $myOrders -or $myOrders.Count -lt 1) { throw 'Sipariş listesi boş döndü.' }
$orderId = $myOrders[0].id
$results += [pscustomobject]@{ Step = 'ListOrders'; Ok = $true; Detail = $orderId }

Invoke-RestMethod -Method Put -Uri "$base/admin/orders/$orderId/status" -Headers $adminHeaders -ContentType 'application/json' -Body (@{
    status = 'Processing'
} | ConvertTo-Json) | Out-Null
$results += [pscustomobject]@{ Step = 'UpdateOrderStatus'; Ok = $true; Detail = 'Processing' }

$results | Format-Table -AutoSize | Out-String