using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;

namespace plugin.ValidateContactEmail
{
    public class ValidateEmail : IPlugin
    {
        // Servicio para escribir trazas (mensajes de depuración del plugin)
        private ITracingService tracingService;

        public void Execute(IServiceProvider serviceProvider)
        {
            // --------------------------------------------
            // 1. Obtener el contexto de ejecución del plugin
            // --------------------------------------------
            // El contexto contiene toda la información del evento:
            // - Qué entidad disparó el plugin
            // - Qué operación (Create, Update, Delete, etc.)
            // - Parámetros de entrada y salida
            // - El usuario que ejecutó la acción
            IPluginExecutionContext context =
                (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            // --------------------------------------------
            // 2. Obtener el Organization Service
            // --------------------------------------------
            // El Organization Service permite:
            // - Leer registros
            // - Crear registros
            // - Actualizar registros
            // - Ejecutar mensajes especiales
            IOrganizationServiceFactory serviceFactory =
                (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            // Aquí creamos el servicio actuando como el usuario que ejecutó la operación
            IOrganizationService service =
                serviceFactory.CreateOrganizationService(context.UserId);

            // --------------------------------------------
            // 3. Obtener el Tracing Service
            // --------------------------------------------
            // El tracing service permite escribir mensajes en los logs del plugin.
            // Es útil para depurar cuando algo falla.
            tracingService =
                (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            // --------------------------------------------
            // 4. Escribir una traza de prueba
            // --------------------------------------------
            // Esto aparece en Plugin Trace Logs y permite validar que el plugin empezó bien.
            tracingService.Trace("Inicializado trace service");

            // --------------------------------------------

            // 5. Lógica del plugin

            if (context.MessageName != "Create" && context.MessageName !="Update")
            {
                return;
            }
            if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity))
            {
                return;
            }

            Entity target = (Entity)context.InputParameters["Target"];
            if (target.LogicalName != "contact")
            {
                return;
            }


            //Ejecutar validacion
           ValidarEmail(target);
        }
        public void ValidarEmail(Entity contact)
        {


            string email = null;
            if (contact.Contains("emailaddress1"))
            {
                email = contact.GetAttributeValue<string>("emailaddress1");
            }
            else
            {
                email = null;
            }
            if (string.IsNullOrWhiteSpace(email)) {
                throw new InvalidPluginExecutionException($"Correo electronico vacio o null {email}");
            }
            
        }
    }

}
