# Dynamics 365 Plugin - Validate Contact Email
<img src="./logo.svg" width="420"/>

Este repositorio contiene un plugin desarrollado para Microsoft Dynamics 365 / Dataverse que valida el campo **emailaddress1** del Contacto y bloquea la creación o actualización si el valor está vacío.

---

## 📌 Funcionalidad

El plugin:
- Se ejecuta en los mensajes **Create** y **Update**
- En el **Stage 20 – PreOperation**
- De forma **Síncrona**
- Bloquea el registro con una excepción si:
  - El email es null
  - El email está vacío
  - El email contiene solo espacios

---

## 🧩 Detalles Técnicos

**Lenguaje:** C#  
**Framework:** .NET Framework (Plugin Library)  
**SDK:** Microsoft.Xrm.Sdk  
**Tipo:** Plugin ejecutado en sandbox sobre la entidad `contact`

---

## 📂 Estructura del proyecto

/ValidateContactEmailPlugin
├── ValidateContactEmailPlugin.csproj
├── ValidateEmail.cs
├── Properties/
├── (bin) ← ignorado
├── (obj) ← ignorado


---

## ⚙ Registro del Plugin

Se deben registrar dos Steps:

### 1️⃣ Create - PreOperation
- Message: **Create**
- Primary Entity: **contact**
- Stage: **20 (PreOperation)**
- Mode: **Synchronous**
- Execution Order: 1

### 2️⃣ Update - PreOperation
- Message: **Update**
- Primary Entity: **contact**
- Filtering Attributes: **emailaddress1**
- Stage: **20**
- Mode: **Synchronous**

---

## 📝 Lógica del Plugin (simplificada)

```csharp
if (string.IsNullOrWhiteSpace(email))
{
    throw new InvalidPluginExecutionException("El correo electrónico es obligatorio.");
}

🔍 Depuración

Para monitorear la ejecución:

Activar Plugin Trace Logs en System Settings

Revisar Settings → Plugin Trace Log

Buscar trazas como:

Inicializado trace service

📦 Despliegue

Para desplegar:

Construir el proyecto en Visual Studio (Release)

Generar la DLL firmada

Usar Plugin Registration Tool

Cargar la Assembly

Registrar Steps

(Opcional) Incluir en una solución administrada para mover entre entornos

👤 Autor

Jeisson Triana
Desarrollador especializado en Dynamics 365 & Power Platform
Repositorio mantenido como parte de su formación hacia Arquitecto de Soluciones

🏷 Licencia

Libre para uso educativo o empresarial.


---

Copyright (c) 2025 Jeisson Triana

Permission is hereby granted, free of charge, to any person obtaining a copy...
