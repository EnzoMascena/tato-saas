-- Una sola vez, en el primer despliegue (doc 08): docker compose run --rm sqlcmd -i /sql/inicial.sql
-- La base, en modelo de recuperación completo para poder hacer backups del registro cada hora (D-64), y el login
-- de la API, dueño solo de su base: la API nunca entra como sa. Las migraciones también usan ese login (D-63).
-- La contraseña sale de la variable SQL_TATO_CONTRASENIA del .env.

CREATE DATABASE Tato;
GO

-- Explícito: una base nueva copia el modelo de la base model, y en modelo simple no hay backups del registro.
ALTER DATABASE Tato SET RECOVERY FULL;
GO

CREATE LOGIN tato WITH PASSWORD = '$(SQL_TATO_CONTRASENIA)', DEFAULT_DATABASE = Tato;
GO

USE Tato;
CREATE USER tato FOR LOGIN tato;
ALTER ROLE db_owner ADD MEMBER tato;
GO
