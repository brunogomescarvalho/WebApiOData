# WebApi OData – Projeto de Estudo

## Visão Geral

Este projeto tem como objetivo demonstrar o uso do **OData** em uma **Web API ASP.NET Core**, permitindo a realização de consultas avançadas por meio de filtros, ordenação, paginação e expansão de entidades.

A aplicação utiliza **Entity Framework Core** com banco de dados relacional e expõe endpoints OData voltados para estudo e experimentação.

---

## Objetivo

- Demonstrar o uso prático do framework OData
- Explorar consultas utilizando queries padronizadas
- Integrar OData com Entity Framework Core
- Disponibilizar exemplos práticos de consumo via Postman

---

## Tecnologias Utilizadas

- ASP.NET Core Web API  
- Entity Framework Core  
- OData  
- SQLite  
- Swagger  
- Postman  

---

## Modelo de Domínio

O projeto trabalha com as seguintes entidades:

- **Customer**
- **Order**
- **Product**

Relacionamentos:
- Customer possui vários Orders  
- Order possui vários Products  

---

## OData

A API expõe endpoints OData na rota base:


Entidades disponíveis:
- `/odata/Customers`
- `/odata/Orders`
- `/odata/Products`

Recursos habilitados:
- `$filter`
- `$select`
- `$orderby`
- `$expand`
- `$count`
- `$top`

---

## Exemplos de Consultas

- `/odata/Products?$filter=price gt 100`
- `/odata/Orders?$orderby=createdDate desc`
- `/odata/Orders?$expand=customer`

---

## Collection Postman

Coleção de requisições para teste disponível em:

Documents/postman.json

---