#!/bin/bash
echo "Aguardando SQL Server iniciar..."
sleep 20

echo "Restaurando banco de dados..."
/opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P $24545389Ma@ -i /var/opt/mssql/scripts/restore.sql

echo "Restauro concluído."