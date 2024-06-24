using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.DurableTask;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace ST10282017_PoeDurableFunctions
//(Mrzyglod, 2022)
{
    public static class Function
    {
        [FunctionName("Function1")]
        // Orchestrator function to coordinate the sequence of activities
        public static async Task<List<string>> RunOrchestrator(
            [OrchestrationTrigger] IDurableOrchestrationContext context)
        {
            var outputs = new List<string>();

            // Calls the InventoryUpdates activity function
            outputs.Add(await context.CallActivityAsync<string>(nameof(InventoryUpdates), ""));
            // Calls the PaymentProcessing activity function
            outputs.Add(await context.CallActivityAsync<string>(nameof(PaymentProcessing), ""));
            // Calls the OrderConfirmation activity function
            outputs.Add(await context.CallActivityAsync<string>(nameof(OrderConfirmation), ""));

            return outputs;
        }

        //the durable function that updates the inventory
        [FunctionName(nameof(InventoryUpdates))]
        public static string InventoryUpdates([ActivityTrigger] string name, ILogger log)
        {
            log.LogInformation("Updating the inventory...");
            return $"Inventory updated successfuly";
        }//(Likness, 2019)

        //the durable function that processes the payment
        [FunctionName(nameof(PaymentProcessing))]
        public static string PaymentProcessing([ActivityTrigger] string name, ILogger log)
        {
            log.LogInformation("Processing the payment...");
            return $"Payment processed.";
        }//(Likness, 2019)

        //the durable function the confirms the order
        [FunctionName(nameof(OrderConfirmation))]
        public static string OrderConfirmation([ActivityTrigger] string name, ILogger log)
        {
            log.LogInformation("Confirming the order...");
            return $"Order confirmed.";
        }//(Likness, 2019)


        //the http trigger
        [FunctionName("Function1_HttpStart")]
        public static async Task<HttpResponseMessage> HttpStart(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestMessage req,
            [DurableClient] IDurableOrchestrationClient starter,
            ILogger log)
        {
            // Starts the orchestration with the specified orchestrator function name
            string instanceId = await starter.StartNewAsync("Function1", null);

            log.LogInformation("Started orchestration with ID = '{instanceId}'.", instanceId);

            return starter.CreateCheckStatusResponse(req, instanceId);
        }
    }
}
//References:
//Likness, J., 2019.Introducing Durable Entities for Serverless State. [Online]
//Available at: https://medium.com/microsoftazure/introducing-durable-entities-for-serverless-state-3484e63fe0ae
//[Accessed 15 June 2024].
//Mrzyglod, K., 2022.Azure for developers.Second ed. Birmingham: Packt.


