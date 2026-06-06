# Semana 1: Principios SOLID y Clean Code aplicado a casos simples

**Módulo:** 1
**Bloque:** Diseño de Componentes y Limpieza de Código
**Duración sincrónica:** 1h30
**Carga total sugerida:** 7.5 horas semanales
**Producto de la semana:** evidencia conceptual en GitHub.

---

## 1. Resultado de aprendizaje

Al finalizar la semana, el estudiante será capaz de:

- Reconocer responsabilidades mezcladas en código o pseudocódigo.
- Explicar los principios SOLID con ejemplos sencillos.
- Proponer una separación conceptual de responsabilidades sin tener que programar una solución completa.

---

## 2. Contexto profesional

SOLID ayuda a responder una pregunta básica: "si esto cambia, qué otras partes se rompen?". Para un estudiante junior, lo importante no es memorizar siglas, sino aprender a mirar un ejemplo simple y detectar cuándo una función, clase o módulo hace demasiadas cosas.

Clean Code complementa esa mirada. Nombres claros, pasos pequenos y responsabilidades visibles facilitan que otra persona entienda una solución. La arquitectura empieza con decisiones pequenas: separar validación, reglas, datos, mensajes y presentación.

---

## 3. Conceptos clave

- **Responsabilidad única**
- **Acoplamiento**
- **Dependencia explícita**
- **Nombres claros**
- **Separación conceptual**

---

## 4. Mapa visual del tema

```mermaid
flowchart TD
    Caso[código o pseudocódigo con responsabilidades mezcladas]
    Caso --> Problemas[Detectar problemas]
    Problemas --> Separacion[Proponer separación]
    Separacion --> Diagrama[Diagrama simple]
    Separacion --> README[Explicación en README]
```

---

## 5. Actividad guiada

Analizar un ejemplo simple de código o pseudocódigo con malas responsabilidades y proponer una separación conceptual usando SOLID.

Ejemplo de caso:

```text
Una función registra una orden, valida datos, calcula impuestos,
guarda información, envía un correo y genera un mensaje para pantalla.
```

El estudiante debe identificar:

- Qué responsabilidades están mezcladas.
- Qué principio SOLID ayuda a explicar cada problema.
- Cómo separar esas responsabilidades en componentes conceptuales.
- Qué alternativa simple sería suficiente para un sistema pequeño.

---

## 6. Evidencia mínima

El estudiante debe incluir en su repositorio:

```text
/semana-01
|-- README.md
|-- diagrams/
`-- evidencias/
```

El README debe explicar:

- Problema analizado.
- Responsabilidades detectadas.
- Diagrama Mermaid de separación conceptual.
- Principios SOLID aplicados.
- Reflexión corta sobre qué se aprendió.

---

## 7. Criterios de aceptación

- Repositorio en GitHub con historial de commits.
- README claro y entendible para otro estudiante junior.
- Diagrama Mermaid o imagen exportada.
- No se exige una aplicación funcional.
- La propuesta muestra responsabilidades separadas y justificadas.

---

## 8. Preguntas de repaso

1. Qué señal indica que una clase o función tiene demasiadas responsabilidades?
2. Cómo ayuda SOLID a reducir el costo de cambio?
3. Cuándo una separación puede ser exagerada para un sistema pequeño?
4. Qué diferencia hay entre código que funciona y código mantenible?
5. Cómo explicarías tu propuesta a alguien que no conoce SOLID?

---

## 9. Recursos adicionales

- https://en.wikipedia.org/wiki/SOLID
- https://refactoring.guru/refactoring/smells

---

## 10. Checklist de cierre

- [ ] Leí la teoría y entendí el mapa visual.
- [ ] Analicé el caso propuesto.
- [ ] Documente responsabilidades y decisiones.
- [ ] Agregue un diagrama simple.
- [ ] Subí la evidencia conceptual a GitHub.
