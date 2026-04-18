-- Run this as superuser (postgres) to create the database
CREATE DATABASE "MathieuStoreDB"
    WITH
    OWNER = postgres
    ENCODING = 'UTF8'
    LC_COLLATE = 'Russian_Russia.1251'
    LC_CTYPE = 'Russian_Russia.1251'
    TEMPLATE = template0
    CONNECTION LIMIT = -1;
