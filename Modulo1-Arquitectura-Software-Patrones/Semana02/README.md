# Semana 2: Patrones de diseño esenciales

**Módulo:** 1
**Bloque:** Diseño de Componentes y Limpieza de Código
**Duración sincrónica:** 1h30
**Carga total sugerida:** 7.5 horas semanales
**Producto de la semana:** evidencia conceptual en GitHub.

---

## 1. Resultado de aprendizaje

Al finalizar la semana, el estudiante será capaz de:

- Identificar patrones de diseño en casos cotidianos o pseudocódigo.
- Explicar cuando un patrón ayuda y cuando agrega complejidad innecesaria.
- Comparar una solución simple contra una solución con patrón.

---

## 2. Contexto profesional

Los patrones de diseño son nombres compartidos para problemas comunes. Ayudan a conversar con otros desarrolladores, pero no son una lista de recetas obligatorias. Un patrón debe resolver una necesidad visible: crear objetos de varias formas, adaptar una interfaz externa, agregar comportamiento sin tocar una clase o simplificar un proceso complejo.

Para nivel junior, la meta es reconocer el problema antes que memorizar la implementación. Si una solución simple comunica mejor la idea, puede ser la mejor decisión.

---

## 3. Conceptos clave

- **Factory**
- **Builder**
- **Adapter**
- **Decorator**
- **Facade**
- **Sobreingenieria**

---

## 4. Mapa visual del tema

```mermaid
flowchart TD
    Problema[Problema de diseño]
    Problema --> Simple[solución simple]
    Problema --> Patron[solución con patrón]
    Simple --> Comparar[Comparar claridad y costo]
    Patron --> Comparar
    Comparar --> decisión[decisión documentada]
```

---

## 5. Actividad guiada

Identificar patrones de diseño en casos cotidianos o pseudocódigo, explicando cuando si y cuando no aplicarlos.

Casos sugeridos:

- Un sistema debe elegir entre envio por correo, SMS o notificacion interna.
- Una pantalla necesita mostrar datos de un proveedor externo con otro formato.
- Un proceso complejo necesita una fachada para ocultar varios pasos.
- Un objeto requiere muchas opciones, pero solo algunas son obligatorias.

Para cada caso, el estudiante debe indicar:

- Patron posible.
- Problema que resolveria.
- Alternativa más simple.
- Riesgo de usar el patrón sin necesidad.

---

## 6. Evidencia mínima

El estudiante debe incluir en su repositorio:

```text
/semana-02
|-- README.md
|-- diagrams/
`-- evidencias/
```

El README debe contener:

- Dos o tres casos analizados.
- Diagrama Mermaid de al menos un caso.
- Comparacion entre solución simple y solución con patrón.
- decisión final sobre cuando aplicar el patrón.

---

## 7. Criterios de aceptación

- Repositorio en GitHub con historial de commits.
- Explicaciones en español claro y nivel junior.
- No se exige implementar Factory, Builder, Adapter, Decorator ni Facade en un lenguaje especifico.
- Cada patrón se conecta con un problema real o ficticio.
- Se explica al menos un caso donde conviene no usar un patrón.

---

## 8. Preguntas de repaso

1. Qué problema debe existir antes de aplicar un patrón?
2. Como detectar que una solución esta sobreingenierizada?
3. Qué diferencia hay entre Adapter y Facade?
4. por qué un patrón puede mejorar la comunicación del equipo?
5. Qué patrón aplicarias a un caso de notificaciones y por qué?

---

## 9. Recursos adicionales

- https://refactoring.guru/design-patterns
- https://sourcemaking.com/design_patterns

---

## 10. Checklist de cierre

- [ ] Analicé casos cotidianos o pseudocódigo.
- [ ] Compare solución simple contra solución con patrón.
- [ ] Documente cuando usar y cuando evitar cada patrón.
- [ ] Agregue un diagrama simple.
- [ ] Subí la evidencia conceptual a GitHub.
