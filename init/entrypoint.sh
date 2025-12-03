


/opt/mssql/bin/sqlservr &


echo "Aguardando SQL Server inicializar..."
for i in {1..60}; do
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -Q "SELECT 1" &> /dev/null
    if [ $? -eq 0 ]; then
        echo "✅ SQL Server está pronto!"
        break
    fi
    echo "Tentativa $i/60..."
    sleep 2
done


echo "Verificando banco de dados BrasilWheaterDb..."
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -i /docker-entrypoint-initdb.d/restore.sql

echo "✅ Inicialização completa!"

wait