# Kiosko

Bounded context independiente de Editorial, casas, clubes y bandas. Su lenguaje inicial es tienda y catálogo. Expone un directorio público de espacios de tienda y el catálogo de cada uno.

Esta primera etapa contiene tres espacios provisionales, identificados con isPlaceholder. No representan comerciantes reales. Todos los catálogos están vacíos. No hay productos, precios, pagos, pedidos ni cambios en Supabase.

Domain define los modelos y el puerto de catálogo; Application coordina la consulta; Infrastructure carga el archivo local; Interfaces publica REST. Las futuras reglas de administración y productos se añadirán dentro del contexto.
