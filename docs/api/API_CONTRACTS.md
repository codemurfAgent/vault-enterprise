# Vault API Contracts

Base path: `/api/v1`

## Auth

```http
POST /auth/login
POST /auth/refresh
POST /auth/logout
POST /auth/mfa/verify
```

## Vaults

```http
GET    /vaults?type=team&cursor=
POST   /vaults
GET    /vaults/{vaultId}
PATCH  /vaults/{vaultId}
DELETE /vaults/{vaultId}
```

## Files

```http
GET    /vaults/{vaultId}/items?folderId=&cursor=&view=grid
POST   /uploads/multipart
PUT    /uploads/{uploadId}/parts/{partNumber}
POST   /uploads/{uploadId}/complete
POST   /files/{fileId}/copy
POST   /files/{fileId}/move
PATCH  /files/{fileId}/rename
DELETE /files/{fileId}
GET    /files/{fileId}/versions
POST   /files/{fileId}/restore-version
GET    /files/{fileId}/preview
```

## Sharing

```http
GET    /shares
POST   /shares
PATCH  /shares/{shareId}
DELETE /shares/{shareId}
GET    /public/s/{token}
```

## Activity

```http
GET /activity?scope=security&type=file.deleted&cursor=
```

## Devices

```http
GET    /devices
PATCH  /devices/{deviceId}
POST   /devices/{deviceId}/logout
```

## Transfers

```http
GET /transfers
GET /transfers/live websocket
POST /transfers/{transferId}/retry
POST /transfers/{transferId}/cancel
```

