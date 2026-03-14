# 🌟 Life & List Manager

**Life & List Manager** es una aplicación integral de gestión personal diseñada para ayudarte a organizar tus hábitos diarios y tus listas de tareas o compras de manera eficiente, con una interfaz moderna, vibrante y minimalista.

El proyecto está desarrollado con tecnología **.NET 10** y **MudBlazor v9**, ofreciendo una experiencia fluida y consistente tanto en navegadores web como en dispositivos móviles.

---

## 🚀 Características Principales

### 🧘 Módulo de Vida (Gestión de Hábitos)
- **Dashboard Visual:** Gráficas de progreso (barras y líneas) y etiquetas dinámicas.
- **Checkeo Diario:** Registro interactivo de hábitos con bloqueo inteligente tras su completado.
- **Gestión Completa:** CRUD de hábitos con edición mediante diálogos emergentes y sincronización histórica.

### 🛒 Módulo de Listas (Organización)
- **Categorización:** Crea y gestiona diferentes listas (compras, tareas, ideas).
- **Seguimiento Visual:** Barras de progreso por cada lista.
- **Gestión de Ítems:** Separación clara entre elementos pendientes y completados.

---

## 🛠️ Tecnologías Utilizadas
- **Frontend:** Blazor WebAssembly & .NET MAUI Blazor Hybrid.
- **UI:** MudBlazor v9 (Componentes Material Design).
- **Persistencia:** LocalStorage (Los datos se guardan en tu dispositivo).
- **Arquitectura:** MVVM con Servicios Inyectados.

---

## 💻 Instrucciones de Ejecución

### 🌐 Versión Web (Blazor WebAssembly)
Ideal para usar desde cualquier navegador en PC.

1.  Abre una terminal en la raíz del proyecto.
2.  Navega a la carpeta de la aplicación web:
    ```powershell
    cd LifeManagerWeb
    ```
3.  Ejecuta el comando de desarrollo:
    ```powershell
    dotnet watch
    ```
4.  La aplicación se abrirá automáticamente en tu navegador (normalmente en `http://localhost:5205`).

---

### 📱 Versión Móvil (Android APK)
Para instalar la aplicación nativamente en tu celular Android.

1.  Abre una terminal en la raíz del proyecto.
2.  Navega a la carpeta de la aplicación móvil:
    ```powershell
    cd LifeManagerMobile
    ```
3.  Genera el archivo APK firmado para instalación (Release):
    ```powershell
    dotnet publish -f net10.0-android -c Release /p:AndroidKeyStore=false
    ```
4.  **Localiza el archivo APK:**
    Una vez finalizado el proceso, el instalador se encontrará en:
    `bin\Release\net10.0-android\publish\com.companyname.lifemanagermobile-Signed.apk`
5.  Transfiere ese archivo `.apk` a tu celular e instálalo manualmente.

---

## 📂 Estructura del Repositorio
- `LifeManagerWeb/`: Código fuente de la aplicación Web.
- `LifeManagerMobile/`: Proyecto .NET MAUI para la versión móvil nativa.
- `Models/`: Clases de datos compartidas (conceptualmente similares en ambos proyectos).
- `Services/`: Lógica de negocio y persistencia de datos.
