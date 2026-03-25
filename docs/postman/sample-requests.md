## Postman: sample requests

### 1) Login (get JWT)
POST `{{baseUrl}}/auth/login`

Headers:
- `Content-Type: application/json`

Body (raw JSON):
```json
{
  "username": "admin",
  "password": "admin"
}
```

Response:
```json
{
  "accessToken": "....",
  "expiresAt": "2026-03-25T12:34:56.000Z"
}
```

### 2) Create a task
POST `{{baseUrl}}/tasks`

Headers:
- `Content-Type: application/json`
- `Authorization: Bearer {{accessToken}}`

Body (raw JSON):
```json
{
  "title": "Finish report",
  "description": "Write the Q1 report",
  "deadline": "2026-03-30",
  "status": "Pending"
}
```

### 3) Get all tasks
GET `{{baseUrl}}/tasks`

Headers:
- `Authorization: Bearer {{accessToken}}`

### 4) Get task by id
GET `{{baseUrl}}/tasks/{{id}}`

Headers:
- `Authorization: Bearer {{accessToken}}`

### 5) Update a task
PUT `{{baseUrl}}/tasks/{{id}}`

Headers:
- `Content-Type: application/json`
- `Authorization: Bearer {{accessToken}}`

Body (raw JSON):
```json
{
  "title": "Finish report (updated)",
  "description": "Write and review the Q1 report",
  "deadline": "2026-03-30",
  "status": "InProgress"
}
```

### 6) Delete a task
DELETE `{{baseUrl}}/tasks/{{id}}`

Headers:
- `Authorization: Bearer {{accessToken}}`

