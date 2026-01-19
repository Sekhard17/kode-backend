# KØDE Backend API - Documentación Completa

## Checklist de Funcionalidades

### ✅ Fase 1: Estructura Base
- [x] Solución .NET 8 con Clean Architecture
- [x] Domain Layer (entidades, enums, interfaces)
- [x] Application Layer (CQRS + MediatR + FluentValidation)
- [x] Infrastructure Layer (EF Core + PostgreSQL Neon.tech)
- [x] API Layer (controladores delgados)

### ✅ Fase 2: Autenticación
- [x] JWT Authentication con roles
- [x] Registro de usuarios
- [x] Login con generación de token
- [x] Roles: Customer, Admin, SuperAdmin
- [x] Middleware de autenticación

### ✅ Fase 3: Productos y Categorías
- [x] CRUD de categorías
- [x] CRUD de productos con variantes de talla
- [x] Stock por talla (S, M, L, XL, etc.)
- [x] Slugs únicos para SEO
- [x] Filtros y paginación

### ✅ Fase 4: Carrito y Pedidos
- [x] Carrito persistente por usuario
- [x] Validación de stock en tiempo real
- [x] Creación de pedidos desde carrito
- [x] Descuento automático de inventario
- [x] Envío gratis sobre $50.000
- [x] Número de orden único

### ✅ Fase 5: Wishlist
- [x] Lista de deseos por usuario
- [x] Agregar/eliminar productos
- [x] Ver disponibilidad de productos guardados

---

## Configuración

### Ejecutar API
```bash
cd kode-oficial-backend
dotnet run --project src/Kode.API
```

### URLs
- **API**: http://localhost:5133
- **Swagger**: http://localhost:5133/swagger

### Credenciales de prueba
| Email | Password | Rol |
|-------|----------|-----|
| admin@kode.cl | Admin123! | SuperAdmin |

---

## Endpoints API

### 🔐 Autenticación

#### POST `/api/auth/register`
Registra un nuevo usuario.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!",
  "firstName": "Juan",
  "lastName": "Pérez",
  "phone": "+56912345678"
}
```

**Response (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "guid",
    "email": "usuario@ejemplo.com",
    "firstName": "Juan",
    "lastName": "Pérez",
    "role": "Customer"
  }
}
```

**Validaciones:**
- Email válido y único
- Password: mínimo 8 caracteres, mayúscula, minúscula, número

---

#### POST `/api/auth/login`
Inicia sesión y obtiene JWT.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!"
}
```

**Response (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "guid",
    "email": "usuario@ejemplo.com",
    "firstName": "Juan",
    "lastName": "Pérez",
    "role": "Customer"
  }
}
```

---

### 📦 Productos

#### GET `/api/products`
Lista productos con filtros y paginación.

**Query params:**
| Param | Tipo | Default | Descripción |
|-------|------|---------|-------------|
| page | int | 1 | Página actual |
| pageSize | int | 12 | Items por página |
| search | string | null | Búsqueda por nombre |
| categoryId | guid | null | Filtrar por categoría |
| isFeatured | bool | null | Solo destacados |
| onlyActive | bool | true | Solo productos activos |

**Response:**
```json
{
  "items": [
    {
      "id": "guid",
      "name": "Hoodie Boxy Fit V.01",
      "slug": "hoodie-boxy-fit-v-01",
      "price": 45990.00,
      "compareAtPrice": null,
      "hasDiscount": false,
      "discountPercentage": null,
      "primaryImageUrl": "https://...",
      "categoryName": "Hoodies",
      "isAvailable": true
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 12,
  "totalPages": 1
}
```

---

#### GET `/api/products/{id}`
Obtiene producto por ID con todos los detalles.

**Response:**
```json
{
  "id": "guid",
  "name": "Hoodie Boxy Fit V.01",
  "slug": "hoodie-boxy-fit-v-01",
  "description": "Polerón premium...",
  "price": 45990.00,
  "compareAtPrice": 55990.00,
  "hasDiscount": true,
  "discountPercentage": 18,
  "isActive": true,
  "isFeatured": true,
  "categoryId": "guid",
  "categoryName": "Hoodies",
  "images": [
    {
      "id": "guid",
      "url": "https://...",
      "altText": "Vista frontal",
      "displayOrder": 0,
      "isPrimary": true
    }
  ],
  "variants": [
    { "id": "guid", "size": 1, "stock": 5, "sku": "HOO-001-S", "isAvailable": true },
    { "id": "guid", "size": 2, "stock": 10, "sku": "HOO-001-M", "isAvailable": true }
  ]
}
```

**Nota:** Size es un enum: 0=XS, 1=S, 2=M, 3=L, 4=XL, 5=XXL

---

#### POST `/api/products` 🔒 Admin
Crea un nuevo producto.

**Headers:** `Authorization: Bearer {token}`

**Request:**
```json
{
  "name": "Nuevo Producto",
  "description": "Descripción del producto",
  "price": 29990,
  "compareAtPrice": 39990,
  "categoryId": "guid-categoria",
  "isFeatured": false,
  "variants": [
    { "size": 1, "stock": 10 },
    { "size": 2, "stock": 15 },
    { "size": 3, "stock": 8 }
  ]
}
```

---

### 🏷️ Categorías

#### GET `/api/categories`
Lista todas las categorías.

**Query:** `?onlyActive=true`

**Response:**
```json
[
  {
    "id": "guid",
    "name": "Hoodies",
    "slug": "hoodies",
    "imageUrl": null,
    "productCount": 5
  }
]
```

---

#### POST `/api/categories` 🔒 Admin
Crea una categoría.

**Request:**
```json
{
  "name": "Nueva Categoría",
  "description": "Descripción",
  "imageUrl": "https://...",
  "displayOrder": 1
}
```

---

### 🛒 Carrito

> Todos los endpoints requieren autenticación

#### GET `/api/cart`
Obtiene el carrito del usuario.

**Response:**
```json
{
  "items": [
    {
      "id": "guid",
      "productId": "guid",
      "productName": "Hoodie Boxy Fit V.01",
      "productSlug": "hoodie-boxy-fit-v-01",
      "productImageUrl": "https://...",
      "unitPrice": 45990.00,
      "size": 2,
      "quantity": 2,
      "totalPrice": 91980.00,
      "isAvailable": true,
      "availableStock": 10
    }
  ],
  "subtotal": 91980.00,
  "totalItems": 2
}
```

---

#### POST `/api/cart`
Agrega producto al carrito.

**Request:**
```json
{
  "productId": "guid",
  "size": 2,
  "quantity": 1
}
```

**Validaciones:**
- Producto debe existir y estar activo
- Talla debe estar disponible
- Stock suficiente
- Máximo 10 unidades por producto

---

#### PUT `/api/cart/{cartItemId}`
Actualiza cantidad de un item.

**Request:**
```json
{
  "quantity": 3
}
```

---

#### DELETE `/api/cart/{cartItemId}`
Elimina item del carrito.

---

### 📋 Pedidos

> Todos los endpoints requieren autenticación

#### GET `/api/orders`
Lista mis pedidos.

**Query:** `?page=1&pageSize=10`

**Response:**
```json
{
  "items": [
    {
      "id": "guid",
      "orderNumber": "KODE-20260115-9447",
      "status": 0,
      "createdAt": "2026-01-15T03:03:14Z",
      "total": 91980.00,
      "itemCount": 1,
      "firstItemImage": "https://..."
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 10
}
```

**Status enum:** 0=Pending, 1=Confirmed, 2=Processing, 3=Shipped, 4=Delivered, 5=Cancelled

---

#### GET `/api/orders/{orderId}`
Detalle de un pedido.

**Response:**
```json
{
  "id": "guid",
  "orderNumber": "KODE-20260115-9447",
  "status": 0,
  "createdAt": "2026-01-15T03:03:14Z",
  "subtotal": 91980.00,
  "shippingCost": 0,
  "total": 91980.00,
  "shippingInfo": {
    "name": "Juan Pérez",
    "address": "Av. Providencia 1234",
    "city": "Santiago",
    "region": "Metropolitana",
    "postalCode": "7500000",
    "phone": "+56912345678",
    "notes": null
  },
  "trackingNumber": null,
  "shippedAt": null,
  "deliveredAt": null,
  "items": [
    {
      "id": "guid",
      "productName": "Hoodie Boxy Fit V.01",
      "productImageUrl": "https://...",
      "size": 2,
      "quantity": 2,
      "unitPrice": 45990.00,
      "totalPrice": 91980.00
    }
  ]
}
```

---

#### POST `/api/orders`
Crea pedido desde el carrito.

**Request:**
```json
{
  "shipping": {
    "name": "Juan Pérez",
    "address": "Av. Providencia 1234",
    "city": "Santiago",
    "region": "Metropolitana",
    "postalCode": "7500000",
    "phone": "+56912345678",
    "notes": "Dejar en conserjería"
  }
}
```

**Acciones automáticas:**
- Valida stock de todos los productos
- Descuenta inventario
- Calcula envío (gratis sobre $50.000, sino $4.990)
- Limpia el carrito
- Genera número de orden único

---

### ❤️ Wishlist

> Todos los endpoints requieren autenticación

#### GET `/api/wishlist`
Obtiene lista de deseos.

**Response:**
```json
{
  "items": [
    {
      "id": "guid",
      "productId": "guid",
      "productName": "Hoodie Boxy Fit V.01",
      "productSlug": "hoodie-boxy-fit-v-01",
      "productImageUrl": "https://...",
      "price": 45990.00,
      "compareAtPrice": null,
      "hasDiscount": false,
      "isAvailable": true,
      "addedAt": "2026-01-15T03:08:02Z"
    }
  ],
  "totalItems": 1
}
```

---

#### POST `/api/wishlist/{productId}`
Agrega producto a wishlist.

**Response:** `{ "message": "Producto agregado a tu lista de deseos" }`

---

#### DELETE `/api/wishlist/{productId}`
Elimina producto de wishlist.

**Response:** `{ "message": "Producto eliminado de tu lista de deseos" }`

---

## Estructura del Proyecto

```
kode-oficial-backend/
├── src/
│   ├── Kode.Domain/          # Entidades y reglas de negocio
│   ├── Kode.Application/     # CQRS handlers, DTOs, validadores
│   ├── Kode.Infrastructure/  # EF Core, repositorios, servicios
│   └── Kode.API/             # Controllers, middleware
└── Kode.sln
```

---

## Próximos pasos: Frontend Astro

- [ ] Configurar proyecto Astro + TailwindCSS
- [ ] Página de productos con filtros
- [ ] Detalle de producto con selector de talla
- [ ] Carrito de compras
- [ ] Checkout con formulario de envío
- [ ] Dashboard de usuario (pedidos, wishlist)
- [ ] Admin panel (productos, pedidos)
