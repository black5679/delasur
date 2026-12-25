# Reglas de desarrollo para este workspace

## Objetivo
Aplicar un proceso consistente para implementar requerimientos, corregir bugs y mantener la calidad del proyecto.

## Reglas generales
- Entender completamente el requerimiento antes de modificar código.
- Preferir cambios pequeños, locales y fáciles de revisar.
- Respetar la arquitectura actual de backend y frontend.
- Reutilizar patrones y componentes existentes antes de crear nuevos.
- Mantener el código claro, legible y con nombres descriptivos.
- Evitar cambios innecesarios o refactors grandes sin necesidad.

## Reglas para requerimientos
- Analizar impacto en backend, frontend, base de datos y flujo de negocio.
- Buscar el punto de entrada correcto antes de implementar.
- Mantener compatibilidad con el diseño actual del sistema.
- Documentar cambios importantes si afectan comportamiento o contratos.

## Reglas para solucionar problemas
- Investigar la causa raíz antes de aplicar una solución.
- Reproducir el problema o validar el escenario antes de corregir.
- Preferir una solución mínima y específica.
- Verificar con pruebas, build o ejecución relevante después del cambio.
- Si el problema depende de infraestructura o base de datos, validar también el impacto en migraciones y configuración.

## Reglas de calidad
- Seguir principios de TDD siempre que sea posible.
- No asumir que una solución funciona sin verificación.
- Si algo no está claro, pedir aclaración antes de editar.
- Registrar restricciones, supuestos y riesgos cuando el cambio sea complejo.

## Reglas de comunicación
- Explicar el cambio realizado con claridad.
- Indicar si se hicieron pruebas o verificación.
- Señalar límites, riesgos o dependencias si existen.
