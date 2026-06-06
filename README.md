# Curso Introductorio de Arquitectura de Software y CloudOps

Repositorio académico para impartir y estudiar un curso introductorio de 24 semanas sobre arquitectura de software, fundamentos de nube y prácticas DevOps. El curso enseña a entender problemas, Diseñar soluciones, analizar alternativas, documentar decisiones y presentar evidencias simples en GitHub.

> Repositorio oficial del curso: https://github.com/johans08/Curso-Arquitectura-de-Software-y-CloudOps

## 1. Descripción general

El curso enseña fundamentos de arquitectura, nube y DevOps desde un enfoque conceptual, práctico y accesible para estudiantes junior. El hilo conductor es un **caso de referencia conceptual adaptable a cualquier stack**, usado para analizar decisiones como separación de responsabilidades, selección de arquitectura, diseño de nube, seguridad básica, observabilidad y flujo de entrega.

Las tecnologías como .NET, Blazor, SQL Server, AWS, Docker, Kubernetes y Terraform se mantienen como ejemplos opcionales. No son requisitos obligatorios para aprobar las actividades conceptuales.

## 2. Duración y carga académica

- Duración total: **6 meses**.
- Sesiones sincrónicas: **24 sesiones de 1h30**.
- Horas sincrónicas: **36 horas**.
- Carga total de aprovechamiento: **180 horas**.
- Dedicación sugerida: **7.5 horas semanales** entre clase, lectura, actividad guiada y entregables.

## 3. Modalidad de uso del repositorio

Cada semana contiene material para tres momentos:

1. **Estudio previo o posterior:** explicación conceptual, vocabulario técnico, diagramas y preguntas de repaso.
2. **Actividad guiada:** análisis de casos, diagramas Mermaid, comparación de alternativas, matrices de decisión, checklists o reflexiones técnicas.
3. **Evidencia conceptual:** README, diagrama, matriz, ADR corto, checklist o presentación breve subida a GitHub.

## 4. Entregas y GitHub

Todo estudiante debe crear una cuenta en GitHub. Las tareas se documentan en repositorios propios del estudiante. Mientras el sistema propio de evaluación no esté disponible, el estudiante debe subir el enlace de su repositorio o pull request en Classroom.

Formato recomendado de entrega semanal:

```text
Nombre completo:
Semana:
Repositorio GitHub:
Rama o Pull Request:
Resumen del análisis:
decisión principal tomada:
Evidencia conceptual:
Preguntas o dudas:
```

## 5. Enlace de clases

El enlace de clases no cambia durante el curso:

- Google Meet: https://meet.google.com/qms-iube-vak
- Zona horaria: America/Costa_Rica
- Horario base informado: viernes de 7:00 p.m. a 8:30 p.m.

## 6. Estructura del repositorio

```text
.
|-- README.md
|-- docs/
|-- database/
|-- src/
|   `-- ReferenceArchitecture/
|-- infrastructure/
|-- Modulo1-Arquitectura-Software-Patrones/
|-- Modulo2-Cloud-Infrastructure-AWS/
|-- Modulo3-DevOps-Automatizacion/
`-- Evaluaciones/
```

## 7. Cronograma general

| Módulo | Meses | Enfoque | Semanas |
|---|---:|---|---:|
| Módulo 1 | 1 y 2 | Arquitectura de Software y Patrones | 1-8 |
| Módulo 2 | 3 y 4 | Fundamentos de Cloud Infrastructure | 9-16 |
| Módulo 3 | 5 y 6 | Fundamentos de DevOps y operación | 17-24 |

## 8. Sistema de evaluación

| Componente | Ponderación |
|---|---:|
| Actividades conceptuales semanales | 40% |
| Evaluaciones modulares | 30% |
| Proyecto integrador conceptual | 30% |
| Total | 100% |

## 9. Ruta de aprendizaje

```mermaid
flowchart LR
    A[Entender problemas] --> B[Diseñar arquitectura]
    B --> C[Comparar alternativas]
    C --> D[Documentar decisiones]
    D --> E[Analizar nube y operación]
    E --> F[Presentar evidencias]
    F --> G[Proyecto conceptual final]
```

## 10. Requisitos sugeridos

- Cuenta en GitHub.
- Editor de texto o Markdown.
- Navegador web moderno.
- Herramienta para diagramas, como Mermaid, draw.io o Excalidraw.
- Cuenta cloud opcional para explorar servicios sin que sea obligatoria.

## 11. Caso de referencia conceptual

La carpeta `src/ReferenceArchitecture` contiene una aplicación base que puede consultarse como ejemplo opcional. El curso no exige desarrollarla completa. Se usa para observar ideas como capas, contratos, persistencia, comunicación asíncrona y separación de responsabilidades.

El caso puede adaptarse a cualquier stack. Un estudiante puede entregar diagramas, decisiones, matrices y README sin implementar una aplicación funcional.

## 12. Recomendación para instructores

Este repositorio puede usarse de dos maneras:

1. Como **libro introductorio del curso**, leyendo cada README semanal antes de la sesión.
2. Como **guía de actividades conceptuales**, donde el estudiante analiza casos y documenta decisiones en GitHub.

## 13. Libro académico del curso

Para una lectura más continua, revise `docs/07_Libro_academico_del_curso.md`. Este archivo resume las 24 semanas desde un enfoque introductorio: problema que ayuda a entender, importancia, decisión que debe aprenderse y evidencia conceptual esperada.
