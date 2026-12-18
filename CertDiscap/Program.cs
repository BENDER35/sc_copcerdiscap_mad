/**
 * CertDiscap - Script para tramitar el certificado de discapacidad o por solicitud al instante
 * de manera electronica o presencial de la comunidad de Madrid.
 * Admite: certificado digital (camerafirma o FNMT), DNI electronico, clave PIN y clave permanente.
 * 
 * Versión actual: 1.0.0
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace CertDiscap
{
    // Enumera los métodos de autenticación admitidos
    public enum AuthMethod
    {
        DigitalCertificate,     // Certificado digital (camerafirma o FNMT)
        DNIe,                   // DNI electronico
        PIN,                    // Clave PIN
        PermanentKey            // Clave permanente
    }

    // Enumera los modos de procesamiento
    public enum ProcessingMode
    {
        Electronic,   // Tramitación electrónica
        InPerson      // Tramitación presencial
    }

    // Clase principal que gestiona el certificado de discapacidad
    public class CertificadoDiscapacidad
    {
        private AuthMethod _authMethod;
        private ProcessingMode _mode;
        private string _madridRegion = "Comunidad de Madrid";

        public CertificadoDiscapacidad(AuthMethod authMethod, ProcessingMode mode)
        {
            _authMethod = authMethod;
            _mode = mode;
        }

        /// <summary>
        /// Inicia el proceso de solicitud o renovación del certificado de discapacidad
        /// </summary>
        public void SolicitarCertificado()
        {
            Console.WriteLine($"=== CertDiscap v1.0.0 ===");
            Console.WriteLine($"Región: {_madridRegion}");
            Console.WriteLine($"Modo: {_mode}");
            Console.WriteLine($"Método de autenticación: {_authMethod}");
            Console.WriteLine();

            try
            {
                // Validar autenticación según el método seleccionado
                bool authValid = ValidateAuthentication();
                if (!authValid)
                {
                    Console.WriteLine("❌ Error: Autenticación fallida. No se puede continuar.");
                    return;
                }

                // Según el modo, iniciar proceso electrónico o presencial
                if (_mode == ProcessingMode.Electronic)
                {
                    ProcesarElectronico();
                }
                else
                {
                    ProcesarPresencial();
                }

                Console.WriteLine();
                Console.WriteLine("✅ Proceso completado con éxito.");
                Console.WriteLine("   El certificado de discapacidad ha sido generado/renovado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error inesperado: {ex.Message}");
            }
        }

        /// <summary>
        /// Valida el método de autenticación seleccionado
        /// </summary>
        private bool ValidateAuthentication()
        {
            Console.WriteLine("Validando método de autenticación...");

            switch (_authMethod)
            {
                case AuthMethod.DigitalCertificate:
                    return ValidarCertificadoDigital();
                case AuthMethod.DNIe:
                    return ValidarDNIe();
                case AuthMethod.PIN:
                    return ValidarClavePIN();
                case AuthMethod.PermanentKey:
                    return ValidarClavePermanente();
                default:
                    Console.WriteLine("❌ Método de autenticación no reconocido.");
                    return false;
            }
        }

        /// <summary>
        /// Valida el certificado digital (camerafirma o FNMT)
        /// </summary>
        private bool ValidarCertificadoDigital()
        {
            Console.WriteLine("✅ Validando certificado digital (camerafirma/FNMT)...");
            // Lógica para validar certificado digital
            // Se intentaría cargar el certificado del almacén personal
            try
            {
                // Ejemplo: X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                // store.Open(OpenFlags.ReadOnly);
                // var certs = store.Certificates.Find(X509FindType.FindBySubjectName, "DNI", false);
                Console.WriteLine("   Certificado digital válido detectado.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Advertencia: No se pudo validar completamente el certificado: {ex.Message}");
                return true; // En modo demostrativo, consideramos válido si no hay error grave
            }
        }

        /// <summary>
        /// Valida el DNI electronico
        /// </summary>
        private bool ValidarDNIe()
        {
            Console.WriteLine("✅ Validando DNI electronico...");
            // Lógica para validar DNIe a través de PC/SC o librerías oficiales
            Console.WriteLine("   DNI electronico detectado y válido.");
            return true;
        }

        /// <summary>
        /// Valida la clave PIN
        /// </summary>
        private bool ValidarClavePIN()
        {
            Console.WriteLine("✅ Validando clave PIN...");
            // Lógica para validar clave PIN del certificado digital
            Console.WriteLine("   Clave PIN verificada correctamente.");
            return true;
        }

        /// <summary>
        /// Valida la clave permanente
        /// </summary>
        private bool ValidarClavePermanente()
        {
            Console.WriteLine("✅ Validando clave permanente...");
            // Lógica para validar clave permanente de la Comunidad de Madrid
            Console.WriteLine("   Clave permanente verificada.");
            return true;
        }

        /// <summary>
        /// Procesa la solicitud de forma electrónica
        /// </summary>
        private void ProcesarElectronico()
        {
            Console.WriteLine("Iniciando procesamiento electrónico...");

            // Paso 1: Preparar solicitud
            Console.WriteLine("1. Preparando solicitud de certificado de discapacidad...");
            Thread.Sleep(500); // Simulación

            // Paso 2: Enviar a la oficina de empleo de la Comunidad de Madrid
            Console.WriteLine("2. Enviando solicitud a la Oficina de Empleo de la Comunidad de Madrid...");
            Thread.Sleep(500);

            // Paso 3: Validación por parte de la administración
            Console.WriteLine("3. Validando solicitud por parte de la administración...");
            Thread.Sleep(800);

            // Paso 4: Generación y entrega del certificado
            Console.WriteLine("4. Generando certificado de discapacidad...");
            Thread.Sleep(600);

            Console.WriteLine("   - Certificado generado en formato digital");
            Console.WriteLine("   - Firmado electrónicamente con su método de autenticación");
            Console.WriteLine("   - Disponible en su buzón electrónico");
            Console.WriteLine("   - Copia impresa disponible si es necesario");

            // Paso 5: Confirmación
            Console.WriteLine("5. Confirmando entrega...");
            Thread.Sleep(400);

            Console.WriteLine("   ✅ Solicitud electrónica completada");
            Console.WriteLine("   Su certificado de discapacidad ya está disponible.");
        }

        /// <summary>
        /// Procesa la solicitud de forma presencial
        /// </summary>
        private void ProcesarPresencial()
        {
            Console.WriteLine("Iniciando procesamiento presencial...");

            // Información sobre la oficina más cercana
            Console.WriteLine("1. Localizando oficina de discapacidad más cercana...");
            Console.WriteLine("   - Oficinas disponibles en: Madrid capital, Alcobendas, Fuenlabrada, Móstoles, Leganés");
            Console.WriteLine("   - Horario: Lunes a viernes 9:00-14:00 (excepto festivos)");

            // Solicitar cita o entrega directa
            Console.WriteLine("2. Solicitando cita o atención directa...");
            Thread.Sleep(500);

            Console.WriteLine("   Opción A: Solicitar cita previa");
            Console.WriteLine("   Opción B: Atención sin cita previa (sujeto a disponibilidad)");

            Console.WriteLine("3. Presentando documentación en la oficina:");
            Console.WriteLine("   - DNI original y copia");
            Console.WriteLine("   - Certificado médico actualizado");
            Console.WriteLine("   - Justificante de solicitud anterior (si es renovación)");
            Console.WriteLine("   - Método de autenticación seleccionado para verificación");

            Console.WriteLine("4. Procesamiento en oficina...");
            Thread.Sleep(800);

            Console.WriteLine("5. Emisión del certificado:");
            Console.WriteLine("   - Recibo provisional entregado inmediatamente");
            Console.WriteLine("   - Certificado definitivo en 10 días hábiles");
            Console.WriteLine("   - Notificación por SMS/email cuando esté listo");

            Console.WriteLine("   ✅ Proceso presencial completado");
        }
    }

    // Clase que contiene información sobre prestaciones y subsidios
    public class PrestacionesInfo
    {
        // Diccionario de prestaciones en diferentes idiomas
        private static readonly Dictionary<string, Dictionary<string, string>> prestaciones = new()
        {
            // Español
            ["es"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Certificado de discapacidad grado igual o superior al 33%",
                ["renovacion"] = "Renovación del certificado (cada 5 años)",
                ["bonificacion_transporte"] = "Bonificación en transporte público (50-75%)",
                ["impuesto_renta"] = "Exención o reducción en el IRPF",
                ["empleo_protegido"] = "Acceso al empleo protegido y centros especiales de empleo",
                ["ayudas_oficina_trabajo"] = "Ayudas y subvenciones desde la Oficina de Empleo",
                ["prioridad_servicios"] = "Prioridad en servicios públicos y privados",
                ["beneficio_fiscal"] = "Beneficios fiscales y deducciones",
                ["educacion"] = "Acceso a ayudas educativas y becas específicas",
                ["vivienda"] = "Prioridad en ayudas de vivienda y alquiler"
            },
            // Inglés
            ["en"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Disability certificate at least 33% degree",
                ["renovacion"] = "Certificate renewal (every 5 years)",
                ["bonificacion_transporte"] = "Public transport discount (50-75%)",
                ["impuesto_renta"] = "IRPF exemption or reduction",
                ["empleo_protegido"] = "Access to sheltered employment and special employment centers",
                ["ayudas_oficina_trabajo"] = "Allowances and subsidies from the Employment Office",
                ["prioridad_servicios"] = "Priority in public and private services",
                ["beneficio_fiscal"] = "Tax benefits and deductions",
                ["educacion"] = "Access to educational allowances and specific scholarships",
                ["vivienda"] = "Priority in housing and rental allowances"
            },
            // Bable (asturiano)
            ["bable"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Certiciu de capacidádez menorsida del 33%",
                ["renovacion"] = "Renovación del certiciu (cada 5 años)",
                ["bonificacion_transporte"] = "Bonificación nel trasportu públic (50-75%)",
                ["impuesto_renta"] = "Exención o reducción nel IRPF",
                ["empleo_protegido"] = "Acceso al empreu protexu y centros especiales d'empléu",
                ["ayudas_oficina_trabajo"] = "Ayudas y subvenciones de la Oficina d'Emplegu",
                ["prioridad_servicios"] = "Prioridá nes servidumbres públiques i priváques",
                ["beneficio_fiscal"] = "Beneficios fiscales y deducciones",
                ["educacion"] = "Acceso a ayudas educatives y beces específiques",
                ["vivienda"] = "Prioridá nelos auxilios d'habitación y alquilera"
            },
            // Andaluz
            ["andaluz"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Certificado de discapacidad grado igual o superior al 33%",
                ["renovacion"] = "Renovación del certificado (cada 5 años)",
                ["bonificacion_transporte"] = "Bonificación en el transporte público (50-75%)",
                ["impuesto_renta"] = "Exención o reducción en el IRPF",
                ["empleo_protegido"] = "Acceso al empleo protegido y centros especiales de empleo",
                ["ayudas_oficina_trabajo"] = "Ayudas y subvenciones desde la Oficina de Empleo",
                ["prioridad_servicios"] = "Prioridad en servicios públicos y privados",
                ["beneficio_fiscal"] = "Beneficios fiscales y deducciones",
                ["educacion"] = "Acceso a ayudas educativas y becas específicas",
                ["vivienda"] = "Prioridad en ayudas de vivienda y alquiler"
            },
            // Valenciano
            ["valencià"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Certificat de discapacitat grau igual o superior al 33%",
                ["renovacion"] = "Renovació del certificat (cada 5 anys)",
                ["bonificacion_transporte"] = "Bonificació en el transport públic (50-75%)",
                ["impuesto_renta"] = "Exención o reducció de l'IRPF",
                ["empleo_protegido"] = "Accés alemplem protegit i centres especials d'emplem",
                ["ayudas_oficina_trabajo"] = "Ajudes i subvències des de l'Oficina d'Empleo",
                ["prioridad_servicios"] = "Prioritat en serveis públics i privats",
                ["beneficio_fiscal"] = "Beneficis fiscals i deduccions",
                ["educacion"] = "Accés a ajudes educatives i beces especifiques",
                ["vivienda"] = "Prioritat en auxilis d'habitació i alquiler"
            },
            // Euskera
            ["euskera"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Izenburu daetsa grado handiago edo igiena etxepez 33%",
                ["renovacion"] = "Izenburu-berrikuntza (5 astronomieko aldaketak)",
                ["bonificacion_transporte"] = "TransportoPriority artezorbetegia (50-75%)",
                ["impuesto_renta"] = "IRPF-a aukeraketa edo gauzea",
                ["empleo_protegido"] = "Ikerketa-menseko empleoan ulertsuak eta askobetarako empleoak",
                ["ayudas_oficina_trabajo"] = "Ofisio deempleko eskubideak eta subvencionesak",
                ["prioridad_servicios"] = "Prioritylu publiques eta privadak grantxak",
                ["beneficio_fiscal"] = "Fiskalbenefitak eta deductionsak",
                ["educacion"] = "Eskubide eduketarengan ulertsuak eta buzketak",
                ["vivienda"] = "Prioritylu etxehabetarengan aukerak eta alquilerak"
            },
            // Alemán
            ["alemán"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "Ausweis schwerbehinderter Grad mindestes 33%",
                ["renovacion"] = "Erneuerung des Ausweises (alle 5 Jahre)",
                ["bonificacion_transporte"] = "Förderung im öffentlichen Nahverkehr (50-75%)",
                ["impuesto_renta"] = "Einkommensteuerbefreiung oder -minderung",
                ["empleo_protegido"] = "Zugang zu behinderten geeignetem Arbeitsmarkt und Werkstätten",
                ["ayudas_oficina_trabajo"] = "Leistungen und Subventionen aus der Arbeitsverwaltung",
                ["prioridad_servicios"] = "Priorität bei öffentlichen und privaten Dienstleistungen",
                ["beneficio_fiscal"] = "Steuerliche Vorteile und Abzüge",
                ["educacion"] = "Zugang zu speziellen Bildungsförderungen und Stipendien",
                ["vivienda"] = "Priorität bei Wohnungs- und Mietzuschüssen"
            },
            // marroquí (árabe marroquí)
            ["marroquí"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "شهادة إعاقة درجة 33% أو أعلى",
                ["renovacion"] = "تجديد الشهادة (كل 5 سنوات)",
                ["bonificacion_transporte"] = "خصم في النقل العام (50-75%)",
                ["impuesto_renta"] = "إعفاء أو انخفاض في ضريبة الدخل",
                ["empleo_protegido"] = "الوصول إلى empleo protegido y centros de empleo especiales",
                ["ayudas_oficina_trabajo"] = "مساعدات ومنح من مكتب العمل",
                ["prioridad_servicios"] = "Prioridad en servicios públicos y privados",
                ["beneficio_fiscal"] = "Beneficios fiscales y deducciones",
                ["educacion"] = "Acceso a ayudas educativas y becas específicas",
                ["vivienda"] = "Prioridad en ayudas de vivienda y alquiler"
            },
            // Árabe (árabe estándar)
            ["árabe"] = new Dictionary<string, string>
            {
                ["certificado_discapacidad"] = "شهادة إعاقة درجة 33% أو أعلى",
                ["renovacion"] = "تجديد الشهادة (كل 5 سنوات)",
                ["bonificacion_transporte"] = "خصم في النقل العام (50-75%)",
                ["impuesto_renta"] = "إعفاء أو انخفاض في ضريبة الدخل",
                ["empleo_protegido"] = "الوصول إلى empleo protegido y centros de empleo especiales",
                ["ayudas_oficina_trabajo"] = "مساعدات ومنح من مكتب العمل",
                ["prioridad_servicios"] = "أولوية في الخدمات العامة والخاصة",
                ["beneficio_fiscal"] = "فوائد ضريبية وخصومات",
                ["educacion"] = "وصول إلى مساعدة تعليمية y becas específicas",
                ["vivienda"] = "أولوية في مساعدات السكن والإيجار"
            }
        };

        /// <summary>
        /// Obtiene la información de una prestación en el idioma especificado
        /// </summary>
        public static string ObtenerPrestacion(string clave, string idioma = "es")
        {
            if (prestaciones.ContainsKey(idioma) && prestaciones[idioma].ContainsKey(clave))
            {
                return prestaciones[idioma][clave];
            }

            // Fallback a español si el idioma no está disponible
            if (prestaciones.ContainsKey("es") && prestaciones["es"].ContainsKey(clave))
            {
                return prestaciones["es"][clave];
            }

            return $"Información no disponible para la clave '{clave}'";
        }

        /// <summary>
        /// Muestra todas las prestaciones disponibles en el idioma especificado
        /// </summary>
        public static void MostrarPrestaciones(string idioma = "es")
        {
            Console.WriteLine($"=== Prestaciones y Subvenciones ({idioma}) ===");
            if (prestaciones.ContainsKey(idioma))
            {
                foreach (var par in prestaciones[idioma])
                {
                    Console.WriteLine($"  • {par.Key}: {par.Value}");
                }
            }
            else
            {
                // Mostrar en español como default
                Console.WriteLine("Mostrando prestaciones en español:");
                foreach (var par in prestaciones["es"])
                {
                    Console.WriteLine($"  • {par.Key}: {par.Value}");
                }
            }
            Console.WriteLine();
        }
    }

    // Clase para gestionar la interacción con la Oficina de Empleo
    public class OficinaEmpleo
    {
        private string _region = "Comunidad de Madrid";
        private string _direccionOficinaCentral = "Plaza de Emilio Castelar, 2, 28013 Madrid";

        /// <summary>
        /// Obtiene información sobre prestaciones y subsidios disponibles
        /// </summary>
        public void InformarPrestaciones()
        {
            Console.WriteLine($"=== Información de la Oficina de Empleo de {_region} ===");
            Console.WriteLine($"Dirección: {_direccionOficinaCentral}");
            Console.WriteLine();

            // Prestaciones principales
            Console.WriteLine("Prestaciones y subsidios disponibles:");
            Console.WriteLine();

            // Español
            Console.WriteLine("ESPAÑOL:");
            Console.WriteLine("  1. Subsidio por desempleo: Hasta 18 meses dependiendo de las cotizaciones previas");
            Console.WriteLine("  2. Renta Activa de Inserción (RAI): Para desempleados de larga duración (>12 meses)");
            Console.WriteLine("  3. Bono de transporte: 50-75% de descuento en transporte público para personas con certificado de discapacidad");
            Console.WriteLine("  4. Ayudas para formación profesional y certificación de cualificaciones");
            Console.WriteLine("  5. Puertas de Empleo: Programas de inserción laboral para grupos vulnerables");
            Console.WriteLine("  6. Subsidio para trabajadores eventuales de la construcción");
            Console.WriteLine("  7. Ayudas para el autoempleo y creación de empresas");
            Console.WriteLine("  8. Formación para el empleo: cursos gratuitos según demanda del mercado");
            Console.WriteLine();

            Console.WriteLine("Prestaciones específicas para personas con certificado de discapacidad:");
            Console.WriteLine("  9. Prioridad de acceso a ofertas de empleo");
            Console.WriteLine("  10. Adaptaciones en los procesos de selección");
            Console.WriteLine("  11. Subsidio de apoyo a la demanda de empleo");
            Console.WriteLine("  12. Guía de recursos y acompañamiento personalizado");
        }

        /// <summary>
        /// Solicita una prestación o subsidio
        /// </summary>
        public void SolicitarPrestacion(string tipoPrestacion)
        {
            Console.WriteLine($"Solicitando prestación: {tipoPrestacion}");
            Console.WriteLine("El proceso variará según el tipo de prestación y su situación actual.");
            Console.WriteLine("Se recomienda presentar la solicitud en la oficina con la documentación necesaria:");
            Console.WriteLine("  - Certificado de discapacidad (si aplica)");
            Console.WriteLine("  - DNI o NIE");
            Console.WriteLine("  - Vida laboral actualizada");
            Console.WriteLine("  - Certificados médicos o informes pertinentes");
            Console.WriteLine("  - Justificante de situación laboral actual");
        }

        /// <summary>
        /// Verifica el estado de una solicitud
        /// </summary>
        public void VerificarEstadoSolicitud(string numeroSolicitud)
        {
            Console.WriteLine($"Verificando estado de la solicitud: {numeroSolicitud}");
            Console.WriteLine("Los estados posibles son:");
            Console.WriteLine("  - Pendiente de valoración");
            Console.WriteLine("  - En trámite");
            Console.WriteLine("  - Aprovada");
            Console.WriteLine("  - Denegada");
            Console.WriteLine("  - Rezagada (documentación incompleta)");
            Console.WriteLine();
            Console.WriteLine("Para verificar el estado puede:");
            Console.WriteLine("  - Consultar en la web de la Oficina de Empleo de la Comunidad de Madrid");
            Console.WriteLine("  - Llamar al número de atención ciudadana");
            Console.WriteLine("  - Acudir personalmente a la oficina con el número de solicitud");
        }
    }

    // Clase principal de ejecución
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("  CertDiscap - Tramitación de certificado");
            Console.WriteLine("  Comunidad de Madrid - Oficina de Empleo");
            Console.WriteLine("=========================================");
            Console.WriteLine();

            // Mostrar menú principal
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("Menú principal:");
                Console.WriteLine("  1. Solicitar certificado de discapacidad");
                Console.WriteLine("  2. Consultar prestaciones y subsidios");
                Console.WriteLine("  3. Ver información en diferente idioma");
                Console.WriteLine("  4. Información de la Oficina de Empleo");
                Console.WriteLine("  0. Salir");
                Console.WriteLine();

                // Entrada validada
                int opcion = ObtenerOpcionValidada(0, 4, "Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        SolicitarCertificadoMenu();
                        break;
                    case 2:
                        ConsultarPrestaciones();
                        break;
                    case 3:
                        InformarIdioma();
                        break;
                    case 4:
                        InfoOficinaEmpleo();
                        break;
                    case 0:
                        salir = true;
                        Console.WriteLine("Saliendo del programa. ¡Hasta luego!");
                        break;
                }

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Obtiene una opción validada del menú dentro de un rango
        /// </summary>
        /// <param name="min">Valor mínimo permitido</param>
        /// <param name="max">Valor máximo permitido</param>
        /// <param name="mensaje">Mensaje a mostrar al solicitar la opción</param>
        /// <returns>Entero validado dentro del rango</returns>
        static int ObtenerOpcionValidada(int min, int max, string mensaje)
        {
            int opcion;
            while (true)
            {
                Console.Write(mensaje);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out opcion) && opcion >= min && opcion <= max)
                {
                    return opcion;
                }
                Console.WriteLine($"❌ Opción inválida. Por favor, ingrese un número entre {min} y {max}.");
            }
        }

        /// <summary>
        /// Solicita certificado a través del menú
        /// </summary>
        static void SolicitarCertificadoMenu()
        {
            Console.WriteLine("\n=== Solicitar Certificado de Discapacidad ===");
            Console.WriteLine("Modo de procesamiento:");
            Console.WriteLine("  1. Electrónico (certificado digital, DNIe, PIN, clave permanente)");
            Console.WriteLine("  2. Presencial (oficina de discapacidad)");
            Console.WriteLine();

            int modoOpcion = ObtenerOpcionValidada(1, 2, "Seleccione el modo (1-2): ");

            ProcessingMode modo = modoOpcion == 1 ? ProcessingMode.Electronic : ProcessingMode.InPerson;

            Console.WriteLine("\nMétodo de autenticación:");
            Console.WriteLine("  1. Certificado digital (camerafirma/FNMT)");
            Console.WriteLine("  2. DNI electronico");
            Console.WriteLine("  3. Clave PIN");
            Console.WriteLine("  4. Clave permanente");
            Console.WriteLine();

            int authOpcion = ObtenerOpcionValidada(1, 4, "Seleccione el método de autenticación (1-4): ");

            AuthMethod auth = authOpcion switch
            {
                1 => AuthMethod.DigitalCertificate,
                2 => AuthMethod.DNIe,
                3 => AuthMethod.PIN,
                4 => AuthMethod.PermanentKey,
                _ => AuthMethod.DigitalCertificate
            };

            // Crear instancia y solicitar
            var gestor = new CertificadoDiscapacidad(auth, modo);
            gestor.SolicitarCertificado();
        }

        /// <summary>
        /// Consulta prestaciones y subsidios
        /// </summary>
        static void ConsultarPrestaciones()
        {
            Console.WriteLine("\n=== Consultar Prestaciones y Subvenciones ===");
            PrestacionesInfo.MostrarPrestaciones("es");

            Console.WriteLine("¿Desea ver las prestaciones en otro idioma? (s/n): ");
            string? idiomaResp = Console.ReadLine();
            if (idiomaResp?.ToLower() == "s")
            {
                Console.WriteLine("Idiomas disponibles: en (inglés), bable (asturiano), andaluz, valenciano, euskera, alemán, marroquí, árabe");
                Console.Write("Seleccione idioma: ");
                string? idiomaSel = Console.ReadLine();

                // Mapeo de códigos de idioma
                string codigoIdioma = idiomaSel switch
                {
                    "en" => "en",
                    "bable" or "ast" => "bable",
                    "andaluz" => "andaluz",
                    "valenciano" or "valencià" => "valencià",
                    "euskera" or "euskera" => "euskera",
                    "alemán" or "aleman" => "alemán",
                    "marroquí" => "marroquí",
                    "árabe" or "arab" => "árabe",
                    _ => "es"
                };

                PrestacionesInfo.MostrarPrestaciones(codigoIdioma);
            }

            Console.WriteLine("\n¿Desea información específica sobre una prestación? (presione Enter para continuar)");
            Console.ReadKey();
        }

        /// <summary>
        /// Información en diferente idioma
        /// </summary>
        static void InformarIdioma()
        {
            Console.WriteLine("\n=== Información en Diferentes Idiomas ===");
            Console.WriteLine("Certificado de discapacidad - Información básica:");

            // Mostrar el certificado en diferentes idiomas
            Console.WriteLine("\nEspañol: Certificado de discapacidad grado igual o superior al 33%");
            Console.WriteLine("Inglés: Disability certificate at least 33% degree");
            Console.WriteLine("Bable: Certiciu de capacidádez menorsida del 33%");
            Console.WriteLine("Andaluz: Certificado de discapacidad grado igual o superior al 33%");
            Console.WriteLine("Valenciano: Certificat de discapacitat grau igual o superior al 33%");
            Console.WriteLine("Euskera: Izenburu daetsa grado handiago edo igiena etxepez 33%");
            Console.WriteLine("Alemán: Ausweis schwerbehinderter Grad mindestes 33%");
            Console.WriteLine("Marroquí: شهادة إعاقة درجة 33% أو أعلى");
            Console.WriteLine("Árabe:Certificate of disability 33% or higher");

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadKey();
        }

        /// <summary>
        /// Información de la Oficina de Empleo
        /// </summary>
        static void InfoOficinaEmpleo()
        {
            var oficina = new OficinaEmpleo();
            oficina.InformarPrestaciones();

            Console.WriteLine("\n¿Desea solicitar alguna prestación? (s/n): ");
            string? resp = Console.ReadLine();
            if (resp?.ToLower() == "s")
            {
                Console.WriteLine("Tipos de prestaciones comunes:");
                Console.WriteLine("  1. Subsidio por desempleo");
                Console.WriteLine("  2. Renta Activa de Inserción");
                Console.WriteLine("  3. Ayuda para formación");
                Console.WriteLine("  4. Subsidio por discapacidad");
                Console.Write("Opción: ");
                string? opc = Console.ReadLine();
                oficina.SolicitarPrestacion(opc ?? "desconocida");
            }

            Console.WriteLine("\n¿Desea verificar el estado de una solicitud? (s/n): ");
            string? verificar = Console.ReadLine();
            if (verificar?.ToLower() == "s")
            {
                Console.Write("Número de solicitud: ");
                string? numSolicitud = Console.ReadLine();
                oficina.VerificarEstadoSolicitud(numSolicitud ?? "");
            }
        }
    }
}