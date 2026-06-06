# Semana 3: Monolito, monolito modular y microservicios

**Módulo:** 1
**Bloque:** Diseño de Componentes y Limpieza de Código
**Duración sincrónica:** 1h30
**Carga total sugerida:** 7.5 horas semanales
**Producto de la semana:** evidencia conceptual en GitHub.

---

## 1. Resultado de aprendizaje

Al finalizar la semana, el estudiante será capaz de:

- Comparar monolito, monolito modular y microservicios.
- Usar una matriz de decisión con criterios simples.
- Recomendar una alternativa arquitectónica según el contexto de una empresa ficticia.

---

## 2. Contexto profesional

La decisión no es "monolito malo, microservicios buenos". Un monolito puede ser correcto cuando el equipo es pequeño, el producto está cambiando mucho y todavia no existe una operación madura. Un monolito modular ayuda a ordenar responsabilidades sin asumir la complejidad de sistemas distribuidos. Los microservicios pueden ser útiles cuando se necesitan despliegues independientes, escalamiento por dominio o equipos autónomos, pero también agregan comunicación distribuida, observabilidad, seguridad entre servicios y consistencia eventual.

Un arquitecto junior debe aprender a justificar la decisión con criterios, no con moda tecnológica.

---

## 3. Conceptos clave

- **Monolito**
- **Monolito modular**
- **Microservicios**
- **Bounded context**
- **Trade-off**
- **Matriz de decisión**

---

## 4. Mapa visual del tema

```mermaid
flowchart LR
    Caso[Empresa ficticia] --> Criterios[Criterios de decisión]
    Criterios --> Mono[Monolito]
    Criterios --> Modular[Monolito modular]
    Criterios --> Micro[Microservicios]
    Mono --> Recomendación[Recomendación final]
    Modular --> Recomendación
    Micro --> Recomendación
```

---

## 5. Actividad guiada

Analizar un caso ficticio de empresa y decidir si conviene monolito, monolito modular o microservicios usando una matriz de decisión.

Caso sugerido:

```text
Una tienda en línea pequeña vende productos locales.
Tiene 3 desarrolladores, pocos usuarios al inicio, cambios frecuentes
en Catálogo y pagos, y quiere crecer durante el proximo año.
```

La matriz debe considerar:

- tamaño del equipo.
- Frecuencia de cambios.
- Necesidad de escalamiento.
- Riesgo operacional.
- Complejidad de datos.
- Costo de mantenimiento.

---

## 6. Evidencia mínima

El estudiante debe incluir en su repositorio:

```text
/semana-03
|-- README.md
|-- diagrams/
`-- evidencias/
```

El README debe contener:

- Descripción del caso ficticio.
- Matriz de decisión corta.
- Diagrama Mermaid de la alternativa recomendada.
- Recomendación final.
- Riesgos y condiciones para cambiar de estrategia en el futuro.

---

## 7. Criterios de aceptación

- Repositorio en GitHub con historial de commits.
- Matriz clara, corta y facil de leer.
- Recomendación justificada con criterios.
- No se exige dividir una aplicación real en Módulos o servicios.
- Se reconocen trade-offs de la alternativa elegida.

---

## 8. Preguntas de repaso

1. En qué casos un monolito puede ser una buena decisión?
2. Qué problema intenta resolver un monolito modular?
3. Qué costos nuevos aparecen con microservicios?
4. Qué criterios incluirías en una matriz de decisión?
5. qué señales indicarian que una empresa puede evolucionar a microservicios?

---

## 9. Recursos adicionales

- https://martinfowler.com/articles/microservices.html
- https://martinfowler.com/bliki/MonolithFirst.html

---

## 10. Checklist de cierre

- [ ] Analicé el caso ficticio.
- [ ] Complete una matriz de decisión corta.
- [ ] Documente la recomendación final.
- [ ] Agregue un diagrama simple.
- [ ] Subí la evidencia conceptual a GitHub.
