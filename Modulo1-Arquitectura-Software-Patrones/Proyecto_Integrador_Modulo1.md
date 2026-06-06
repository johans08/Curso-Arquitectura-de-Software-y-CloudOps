# Proyecto integrador del Módulo 1

## Nombre

Caso de estudio documentado de un sistema de órdenes

## Objetivo

Diseñar y documentar una solución conceptual para un sistema de órdenes. El entregable debe demostrar comprensión de responsabilidades, patrones aplicables, contratos, datos, riesgos y decisiones arquitectónicas, sin exigir la construcción de una aplicación funcional.

## Alcance conceptual mínimo

- Descripción clara del problema y usuarios principales.
- Diagrama de contexto.
- Diagrama de componentes.
- Matriz de decisión entre monolito, monolito modular y microservicios.
- Explicacion de patrones aplicables y casos donde no conviene aplicarlos.
- Propuesta de modelo de datos conceptual.
- Riesgos y mitigaciones.
- Checklist de seguridad básica.

## Entregables

```text
README.md
diagrams/
decisiones/
evidencias/
presentación/
```

## Diagrama sugerido

```mermaid
flowchart LR
    Cliente[Cliente] --> Sistema[Sistema de órdenes]
    Operador[Operador interno] --> Sistema
    Sistema --> Catálogo[Catálogo]
    Sistema --> órdenes[Gestión de órdenes]
    Sistema --> Pagos[Pagos o confirmacion]
    Sistema --> Notificaciones[Notificaciones]
    Sistema --> Datos[(Datos conceptuales)]
```

## Evidencia esperada

El repositorio del estudiante debe permitir que otra persona entienda:

- Qué problema se quiere resolver.
- Que límites tendria el sistema.
- Qué alternativa arquitectónica se recomienda.
- Que riesgos existen y como se podrian mitigar.
- Que decisiones se tomaron y por qué.

## Rúbrica

| Criterio | Ponderación |
|---|---:|
| Claridad del problema | 15% |
| Diagramas | 25% |
| Decisiones arquitectónicas | 25% |
| Riesgos y trade-offs | 20% |
| Documentacion y presentación | 15% |
