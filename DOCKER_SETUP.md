# Docker Setup Guide

## Prerequisites
- Docker and Docker Compose installed on your system

## Running the Application

### Using Docker Compose (Recommended)

From the project root directory, run:

```bash
docker-compose up --build
```

This will start three services:
- **SQL Server** on `localhost:1433`
- **WebAPI** on `localhost:5001`
- **WebApplication** on `localhost:5000`

### Accessing the Application

- **Web Application (MVC)**: http://localhost:5000
- **WebAPI (REST)**: http://localhost:5001/api/product

## Services

### SQL Server
- Container: `sql_server`
- Port: `1433`
- Username: `sa`
- Password: `Password123!@#`
- Database: `ProductDb`

### WebAPI
- Container: `webapi`
- Port: `5001` (host) → `80` (container)
- Serves the REST API endpoints

### WebApplication (MVC)
- Container: `webapp`
- Port: `5000` (host) → `80` (container)
- Serves the web interface for managing products

## Docker Compose Commands

```bash
# Start services in the background
docker-compose up -d --build

# View logs
docker-compose logs -f

# View logs for a specific service
docker-compose logs -f webapi

# Stop services
docker-compose down

# Remove volumes (database data)
docker-compose down -v

# Rebuild images
docker-compose up --build
```

## Notes

- The WebAPI depends on SQL Server being healthy before starting
- The WebApplication depends on WebAPI being available before starting
- All services communicate through the `app-network` bridge network
- Database data is persisted in the `sqlserver_data` volume
