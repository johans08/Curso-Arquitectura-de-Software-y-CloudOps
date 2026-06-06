# Libro académico del curso

Este documento resume la intención pedagógica de las 24 semanas desde un enfoque introductorio. No es un manual de implementación. Su propósito es ayudar al estudiante junior a entender problemas, tomar decisiones razonadas y entregar evidencias conceptuales simples en GitHub.

## Enfoque global

El curso avanza en tres niveles: primero se aprende a pensar en responsabilidades y arquitectura de software, luego se analizan decisiones basicas de nube, y finalmente se documenta como un equipo podría entregar y operar software con prácticas DevOps. Las tecnologías concretas se usan como ejemplos opcionales; el aprendizaje principal está en el razonamiento.

Cada semana responde cuatro preguntas:

- Qué problema ayuda a entender.
- Por qué importa.
- Que decisión debe aprender a tomar el estudiante.
- Qué evidencia conceptual puede entregar.

## Módulo 1: Arquitectura de Software y Patrones

### Semana 1: SOLID y Clean Code

Ayuda a entender por qué el código difícil de leer también es difícil de cambiar. Importa porque los sistemas reales cambian con frecuencia y una mala separación de responsabilidades aumenta el riesgo de errores. El estudiante debe decidir como separar validación, reglas, datos y presentación en un ejemplo simple. Puede entregar un README con pseudocódigo analizado, diagrama Mermaid y reflexión sobre responsabilidades.

### Semana 2: Patrones de diseño

Ayuda a entender que los patrones son respuestas a problemas repetidos, no adornos técnicos. Importa porque un patrón bien elegido puede simplificar comunicación y mantenimiento, pero uno innecesario puede complicar el diseño. El estudiante debe decidir si conviene usar Factory, Adapter, Decorator, Facade u otra opción más simple. Puede entregar una comparación corta de casos, diagrama y conclusión.

### Semana 3: Monolito, monolito modular y microservicios

Ayuda a entender que la arquitectura depende del contexto del negocio, equipo y operación. Importa porque separar servicios antes de tiempo puede aumentar costo y complejidad. El estudiante debe decidir que estilo conviene para una empresa ficticia usando criterios claros. Puede entregar una matriz de decisión, diagrama de la alternativa recomendada y riesgos principales.

### Semana 4: Contratos de API

Ayuda a entender que una API es un contrato entre sistemas o equipos. Importa porque un contrato confuso genera errores de integración y mala experiencia para consumidores. El estudiante debe decidir que recursos, entradas, salidas, errores y versiones debería documentar. Puede entregar un contrato conceptual, ejemplos de requests/responses y checklist de claridad.

### Semana 5: Comunicación asíncrona

Ayuda a entender que no todo proceso debe ocurrir al mismo tiempo. Importa porque algunas tareas pueden separarse para mejorar resiliencia, aunque aparezcan riesgos como duplicados, reintentos y consistencia eventual. El estudiante debe decidir que parte de un flujo debe ser inmediata y que parte puede ocurrir después. Puede entregar un diagrama de eventos, riesgos y mitigaciones.

### Semana 6: Estrategias de datos

Ayuda a entender que no todas las bases de datos resuelven el mismo problema. Importa porque elegir almacenamiento solo por moda puede afectar consistencia, costo y mantenimiento. El estudiante debe decidir si un caso necesita datos relacionales, documentos, clave-valor u otra alternativa. Puede entregar un modelo conceptual, criterios de selección y glosario de entidades.

### Semana 7: Seguridad en el diseño

Ayuda a entender identidad, permisos, tokens y menor privilegio. Importa porque la seguridad no debe agregarse al final como un parche. El estudiante debe decidir que actores existen, que permisos necesitan y que datos deben protegerse. Puede entregar una matriz de roles, checklist de seguridad básica y riesgos de autenticación/autorización.

### Semana 8: Integración conceptual del Módulo

Ayuda a unir responsabilidades, contratos, datos, comunicación y seguridad en un mismo caso. Importa porque la arquitectura se evalua por coherencia, no por piezas aisladas. El estudiante debe decidir como documentar una solución conceptual completa. Puede entregar README del caso, diagramas, decisiones, riesgos y una presentación breve.

## Módulo 2: Fundamentos de Cloud Infrastructure

### Semana 9: Fundamentos de nube y redes virtuales

Ayuda a entender regiones, zonas, redes públicas y privadas. Importa porque no todo componente debe estar expuesto a Internet. El estudiante debe decidir como separar componentes públicos y privados en una arquitectura simple. Puede entregar un diagrama de red conceptual y checklist de exposición.

### Semana 10: Opciones de cómputo

Ayuda a entender diferencias entre máquinas virtuales, contenedores y funciones serverless. Importa porque cada opción implica distinto nivel de control, operación y costo. El estudiante debe decidir que opción de cómputo conviene para un caso pequeño, variable o de alta demanda. Puede entregar una comparación corta y recomendación justificada.

### Semana 11: Almacenamiento

Ayuda a entender almacenamiento de objetos, bloques y datos administrados. Importa porque guardar información también implica retención, protección, recuperación y costo. El estudiante debe decidir donde guardar archivos, datos transaccionales y respaldos. Puede entregar un mapa de datos con criterios de protección.

### Semana 12: Arquitecturas event-driven y serverless

Ayuda a entender procesos activados por eventos y bajo acoplamiento. Importa porque algunas tareas no necesitan servidores permanentes, pero si límites claros. El estudiante debe decidir si un flujo puede modelarse como evento o si requiere una aplicación tradicional. Puede entregar un diagrama de eventos y ventajas/desventajas.

### Semana 13: Bases de datos administradas y disponibilidad

Ayuda a entender backups, restauración, RTO, RPO y alta disponibilidad. Importa porque disponibilidad no significa solo "usar un servicio administrado". El estudiante debe decidir que nivel de continuidad necesita un caso y cuanto riesgo acepta. Puede entregar una matriz simple de disponibilidad y plan de recuperación conceptual.

### Semana 14: Observabilidad

Ayuda a entender logs, métricas, trazas y alertas. Importa porque un sistema sin observabilidad es difícil de diagnosticar. El estudiante debe decidir qué señales observar, cuando alertar y quien responde. Puede entregar un tablero conceptual, lista de alertas y mini runbook.

### Semana 15: Costos e identidad

Ayuda a entender que costo y permisos también son decisiones de arquitectura. Importa porque recursos sin control generan gastos y riesgos. El estudiante debe decidir que etiquetas usar, que permisos mínimos asignar y que límites de presupuesto proponer. Puede entregar checklist de costos, matriz de permisos y reflexión de menor privilegio.

### Semana 16: Caso integrador cloud

Ayuda a unir red, cómputo, datos, seguridad, observabilidad y costos. Importa porque una arquitectura cloud debe explicar por qué cada componente existe. El estudiante debe decidir una propuesta cloud conceptual para un caso de negocio. Puede entregar diagrama, decisiones, riesgos, costos aproximados y presentación breve.

## Módulo 3: Fundamentos de DevOps y operación

### Semana 17: Contenedores

Ayuda a entender el problema de "funciona en mi máquina". Importa porque la consistencia entre ambientes reduce errores, aunque los contenedores no eliminan todas las responsabilidades. El estudiante debe decidir cuando un contenedor aporta valor y cuando basta una guía de ejecución. Puede entregar comparación, checklist y diagrama de flujo de empaquetado.

### Semana 18: Orquestacion

Ayuda a entender por qué existen plataformas como Kubernetes. Importa porque la orquestación resuelve escalamiento y resiliencia, pero agrega complejidad. El estudiante debe decidir si un caso justifica orquestación o si una opción más simple sería suficiente. Puede entregar matriz de decisión y riesgos operativos.

### Semana 19: Infraestructura como código

Ayuda a entender que la infraestructura también puede versionarse y revisarse. Importa porque los cambios manuales son difíciles de auditar y repetir. El estudiante debe decidir que recursos conviene declarar como código y que controles de revisión necesita. Puede entregar un ADR corto, flujo de revisión y checklist de estado.

### Semana 20: Configuracion, secretos y ambientes

Ayuda a entender la diferencia entre código, configuración y secreto. Importa porque mezclar secretos con código genera riesgos de seguridad y despliegue. El estudiante debe decidir que valores cambian por ambiente y como proteger información sensible. Puede entregar matriz de configuración y checklist de secretos.

### Semana 21: Pipelines CI/CD

Ayuda a entender validación automatizada, revisión y trazabilidad. Importa porque un equipo necesita confianza antes de liberar cambios. El estudiante debe decidir que pasos mínimos debería tener un pipeline: revisar, probar, construir, aprobar y publicar evidencia. Puede entregar diagrama de pipeline conceptual y criterios de éxito.

### Semana 22: Estrategias de release

Ayuda a entender Blue/Green, Canary y rollback como formas de reducir riesgo. Importa porque liberar cambios no debería ser una apuesta sin plan de retorno. El estudiante debe decidir que estrategia conviene según usuarios, criticidad y capacidad de observación. Puede entregar comparación corta y plan de rollback conceptual.

### Semana 23: Preparación del proyecto final

Ayuda a ordenar evidencias antes de la presentación. Importa porque comunicar arquitectura requiere coherencia entre problema, decisiones, diagramas y riesgos. El estudiante debe decidir que evidencias demuestran mejor su razonamiento. Puede entregar índice del proyecto, checklist de faltantes y versión preliminar de la presentación.

### Semana 24: presentación final

Ayuda a practicar comunicación técnica. Importa porque un buen profesional no solo propone soluciones: explica decisiones, reconoce límites y responde preguntas. El estudiante debe decidir como contar su caso en pocos minutos, con evidencias claras y honestas. Puede entregar presentación breve, repositorio ordenado y reflexión final.
