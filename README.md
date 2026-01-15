# Facade Pattern – Proceso de Compra 🛒

Este repositorio contiene un ejemplo simple y didáctico del **patrón de diseño Facade**, implementado en **C#**.

El objetivo es mostrar cómo una fachada puede simplificar el uso de varios subsistemas complejos, ofreciendo una interfaz única y sencilla al cliente.

---

## 🧠 ¿Qué es el patrón Facade?

El patrón Facade proporciona una **interfaz simplificada** para un conjunto de clases o subsistemas complejos.

Permite que el cliente:
- No conozca los detalles internos del sistema
- No dependa directamente de múltiples clases
- Trabaje con un punto de acceso único

👉 El patrón Facade **reduce el acoplamiento** y mejora la legibilidad del código.

---

## 🧩 Ejemplo del repositorio

### 📌 Escenario
Simulamos un **proceso de compra**, que internamente requiere:

- Verificar stock
- Procesar el pago
- Enviar el pedido

Cada una de estas tareas pertenece a un **subsistema distinto**.

---

## 🧱 Estructura del patrón en el código

| Rol del patrón | Clase |
|---------------|------|
| Facade | `CompraFacade` |
| Subsystem | `SistemaStock` |
| Subsystem | `SistemaPago` |
| Subsystem | `SistemaEnvio` |
| Client | `Program` |

---

## 🔁 Funcionamiento

El cliente solo interactúa con la fachada:

```csharp
CompraFacade compra = new CompraFacade();
compra.RealizarCompra();

