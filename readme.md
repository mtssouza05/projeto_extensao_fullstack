# Air Quality Monitoring System

Sistema de monitoramento de qualidade do ar com dados meteorológicos do Brasil.

## Requisitos

- Docker e Docker Compose instalados

## Como executar

Clone o repositório e navegue até a pasta do projeto:

```bash
git clone <URL_DO_REPOSITORIO>
cd projeto_extensao_fullstack
```

Suba os containers:

```bash
docker-compose up -d
```

Aguarde alguns minutos para que os serviços inicializem. A aplicação estará disponível em:

- Frontend: http://localhost:5173
- Backend: http://localhost:7193

Para parar os containers:

```bash
docker-compose down
```

## Observações

- O arquivo `BrasilWheaterDb.bak` deve estar presente na pasta `db/`
- O banco de dados será restaurado automaticamente na primeira execução
- Credenciais do SQL Server: usuário `sa`, senha `24545389Ma@`