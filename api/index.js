module.exports = (req, res) => {
  res.setHeader('Content-Type', 'text/html');
  res.status(200).send(`
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Kindergarten API - Swagger Documentation</title>
        <link rel="stylesheet" type="text/css" href="https://cdnjs.cloudflare.com/ajax/libs/swagger-ui/5.11.0/swagger-ui.css" />
        <style>
            html { box-sizing: border-box; overflow: -moz-scrollbars-vertical; overflow-y: scroll; }
            *, *:before, *:after { box-sizing: inherit; }
            body { margin: 0; background: #fafafa; }
        </style>
    </head>
    <body>
        <div id="swagger-ui"></div>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/swagger-ui/5.11.0/swagger-ui-bundle.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/swagger-ui/5.11.0/swagger-ui-standalone-preset.js"></script>
        <script>
            window.onload = function() {
                const spec = {
                    "openapi": "3.0.1",
                    "info": {
                        "title": "KindergartenApi",
                        "version": "v1"
                    },
                    "paths": {
                        "/api/auth/login": {
                            "post": {
                                "tags": ["Auth"],
                                "summary": "Authenticate user and get JWT token",
                                "requestBody": {
                                    "content": {
                                        "application/json": {
                                            "schema": {
                                                "type": "object",
                                                "properties": {
                                                    "email": { "type": "string", "example": "admin@kinder.com" },
                                                    "password": { "type": "string", "example": "Password123!" }
                                                }
                                            }
                                        }
                                    }
                                },
                                "responses": {
                                    "200": { "description": "Login successful" },
                                    "401": { "description": "Invalid email or password" }
                                }
                            }
                        },
                        "/api/auth/register": {
                            "post": {
                                "tags": ["Auth"],
                                "summary": "Register a new user",
                                "requestBody": {
                                    "content": {
                                        "application/json": {
                                            "schema": {
                                                "type": "object",
                                                "properties": {
                                                    "name": { "type": "string" },
                                                    "email": { "type": "string" },
                                                    "password": { "type": "string" },
                                                    "role": { "type": "string", "example": "parent" },
                                                    "region": { "type": "string" },
                                                    "childName": { "type": "string" }
                                                }
                                            }
                                        }
                                    }
                                },
                                "responses": {
                                    "200": { "description": "User registered successfully" }
                                }
                            }
                        },
                        "/api/kindergartens": {
                            "get": {
                                "tags": ["Kindergartens"],
                                "summary": "Get all kindergartens",
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            },
                            "post": {
                                "tags": ["Kindergartens"],
                                "summary": "Create a kindergarten",
                                "security": [{ "Bearer": [] }],
                                "responses": {
                                    "200": { "description": "Created" }
                                }
                            }
                        },
                        "/api/schedules": {
                            "get": {
                                "tags": ["Schedules"],
                                "summary": "Get all schedule items",
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            },
                            "post": {
                                "tags": ["Schedules"],
                                "summary": "Add a schedule item",
                                "security": [{ "Bearer": [] }],
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            }
                        },
                        "/api/payments": {
                            "get": {
                                "tags": ["Payments"],
                                "summary": "Get payment transactions",
                                "security": [{ "Bearer": [] }],
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            },
                            "post": {
                                "tags": ["Payments"],
                                "summary": "Add a payment transaction",
                                "security": [{ "Bearer": [] }],
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            }
                        },
                        "/api/users": {
                            "get": {
                                "tags": ["Users"],
                                "summary": "Get all users",
                                "security": [{ "Bearer": [] }],
                                "responses": {
                                    "200": { "description": "Success" }
                                }
                            }
                        }
                    },
                    "components": {
                        "securitySchemes": {
                            "Bearer": {
                                "type": "http",
                                "scheme": "bearer",
                                "bearerFormat": "JWT"
                            }
                        }
                    }
                };

                const ui = SwaggerUIBundle({
                    spec: spec,
                    dom_id: '#swagger-ui',
                    deepLinking: true,
                    presets: [
                        SwaggerUIBundle.presets.apis,
                        SwaggerUIStandalonePreset
                    ],
                    layout: "StandaloneLayout"
                });
                window.ui = ui;
            };
        </script>
    </body>
    </html>
  `);
};
