# Hypesoft – Backend (API .NET + MongoDB)

API para gerenciamento de **Produtos** e **Categorias**, com controle simples de estoque e endpoints documentados em Swagger.

> Repositório do frontend: https://github.com/LiviaFPrado/desafio-hypesoft-frontend

---

## ✨ Stack

- .NET 8, ASP.NET Core Web API  
- MongoDB (imagem oficial `mongo:7`)  
- CQRS com MediatR  
- FluentValidation, AutoMapper  
- Serilog (logs estruturados)  
- Output Caching, Rate Limiting, CORS  
- Dockerfile multi-stage + Docker Compose  
- Testes: xUnit + FluentAssertions + Moq  
- Swagger/OpenAPI

---

## ▶️ Como rodar (Docker Compose)

**Pré-requisitos:** Docker Desktop.

```bash
# Na raiz do repositório do backend
docker compose up -d --build

# Verificar se subiu
docker compose ps

# Parar tudo
docker compose down
