USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'BrasilWheaterDb')
BEGIN
    RESTORE DATABASE BrasilWheaterDb 
    FROM DISK = '/var/opt/mssql/backup/BrasilWheaterDb.bak' 
    WITH 
        MOVE 'BrasilWheaterDb' TO '/var/opt/mssql/data/BrasilWheaterDb.mdf',
        MOVE 'BrasilWheaterDb_log' TO '/var/opt/mssql/data/BrasilWheaterDb_log.ldf',
        REPLACE,
        STATS = 10;
    
    PRINT 'Banco de dados BrasilWheaterDb restaurado com sucesso!';
END
ELSE
BEGIN
    PRINT 'Banco de dados BrasilWheaterDb já existe.';
END
GO