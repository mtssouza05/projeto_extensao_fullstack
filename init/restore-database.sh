#!/bin/bash

echo "Aguardando SQL Server ficar pronto..."

# Aguarda até o SQL Server aceitar conexões
for i in {1..50}; do
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '24545389Ma@' -C -Q "SELECT 1" &> /dev/null
    if [ $? -eq 0 ]; then
        echo "SQL Server está pronto!"
        break
    fi
    echo "Tentativa $i - Aguardando..."
    sleep 2
done

echo "Verificando se o banco já existe..."
DB_EXISTS=$(/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '24545389Ma@' -C -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = 'BrasilWheaterDb'" -h -1 | tr -d ' ')

if [ "$DB_EXISTS" = "0" ]; then
    echo "Restaurando banco de dados BrasilWheaterDb..."
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '24545389Ma@' -C -Q "
    RESTORE DATABASE BrasilWheaterDb 
    FROM DISK = '/var/opt/mssql/backup/BrasilWheaterDb.bak' 
    WITH 
        MOVE 'BrasilWheaterDb' TO '/var/opt/mssql/data/BrasilWheaterDb.mdf',
        MOVE 'BrasilWheaterDb_log' TO '/var/opt/mssql/data/BrasilWheaterDb_log.ldf',
        REPLACE,
        STATS = 10
    "
    
    if [ $? -eq 0 ]; then
        echo "✅ Banco de dados restaurado com sucesso!"
    else
        echo "❌ Erro ao restaurar banco de dados!"
        exit 1
    fi
else
    echo "⚠️ Banco de dados BrasilWheaterDb já existe. Pulando restore."
fi