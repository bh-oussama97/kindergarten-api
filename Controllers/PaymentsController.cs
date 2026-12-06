using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KindergartenApi.Data;
using KindergartenApi.Models;
using Microsoft.AspNetCore.Authorization;
using Stripe.Checkout;
using Stripe;

namespace KindergartenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly KindergartenDbContext _context;
        private readonly IConfiguration _configuration;

        public PaymentsController(KindergartenDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments() => Ok(await _context.PaymentTransactions.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> AddPayment([FromBody] PaymentTransaction payment)
        {
            _context.PaymentTransactions.Add(payment);
            await _context.SaveChangesAsync();
            return Ok(payment);
        }

        [HttpGet("stripe-history")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStripeHistory([FromQuery] string? secretKey)
        {
            var stripeSecretKey = _configuration["Stripe:SecretKey"] ?? secretKey;
            if (string.IsNullOrEmpty(stripeSecretKey))
            {
                stripeSecretKey = "sk_test_51UhErF2NMj67YX4OC7zW35YkeQp7Nee8E6IVyVCEO3IqP4WTnll8g8SqIdnO3gi5srdDj5OK2H08RWtcJCkmsdds006IgJpUnf";
            }

            try
            {
                StripeConfiguration.ApiKey = stripeSecretKey;
                var sessionService = new SessionService();
                var listOptions = new SessionListOptions { Limit = 20 };
                StripeList<Session> sessions = await sessionService.ListAsync(listOptions);

                var paymentIntentService = new PaymentIntentService();
                var chargeService = new ChargeService();

                var results = new List<object>();

                foreach (var s in sessions.Data)
                {
                    string? receiptUrl = s.Url; // checkout hosted invoice/receipt page if available

                    // If PaymentIntent is present, fetch the charge / payment intent to get the official Stripe receipt URL or hosted PDF receipt
                    if (!string.IsNullOrEmpty(s.PaymentIntentId))
                    {
                        try
                        {
                            var pi = await paymentIntentService.GetAsync(s.PaymentIntentId);
                            if (pi != null && !string.IsNullOrEmpty(pi.LatestChargeId))
                            {
                                var charge = await chargeService.GetAsync(pi.LatestChargeId);
                                if (charge != null && !string.IsNullOrEmpty(charge.ReceiptUrl))
                                {
                                    receiptUrl = charge.ReceiptUrl;
                                }
                            }
                        }
                        catch
                        {
                            // fallback to session url or payment intent id construct
                        }
                    }

                    results.Add(new
                    {
                        id = s.Id,
                        amount = s.AmountTotal.HasValue ? s.AmountTotal.Value / 100.0m : 0,
                        currency = s.Currency?.ToUpper() ?? "USD",
                        status = s.PaymentStatus,
                        customerEmail = s.CustomerDetails?.Email ?? s.CustomerEmail ?? "parent@kinder.com",
                        created = s.Created != default(DateTime) ? s.Created.ToString("yyyy-MM-dd") : DateTime.UtcNow.ToString("yyyy-MM-dd"),
                        receiptUrl = receiptUrl ?? (s.PaymentIntentId != null ? $"https://dashboard.stripe.com/test/payments/{s.PaymentIntentId}" : s.Url),
                        paymentIntentId = s.PaymentIntentId ?? s.Id
                    });
                }

                return Ok(results);
            }
            catch (Exception)
            {
                var localTx = await _context.PaymentTransactions.ToListAsync();
                var fallbackResults = localTx.Select(t => new
                {
                    id = t.Id,
                    amount = t.Amount,
                    currency = "USD",
                    status = t.Status.ToLower(),
                    customerEmail = "parent@kinder.com",
                    created = t.Date,
                    receiptUrl = !string.IsNullOrEmpty(t.StripePaymentId) && t.StripePaymentId.StartsWith("pi_")
                        ? $"https://dashboard.stripe.com/test/payments/{t.StripePaymentId}"
                        : "https://dashboard.stripe.com/test/payments",
                    paymentIntentId = t.StripePaymentId
                });
                return Ok(fallbackResults);
            }
        }

        [HttpPost("create-checkout-session")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CheckoutRequest request)
        {
            var stripeSecretKey = _configuration["Stripe:SecretKey"] ?? request.StripeSecretKey;
            if (string.IsNullOrEmpty(stripeSecretKey))
            {
                stripeSecretKey = "sk_test_51UhErF2NMj67YX4OC7zW35YkeQp7Nee8E6IVyVCEO3IqP4WTnll8g8SqIdnO3gi5srdDj5OK2H08RWtcJCkmsdds006IgJpUnf";
            }

            Stripe.StripeConfiguration.ApiKey = stripeSecretKey;

            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(request.Amount * 100),
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = request.KindergartenName
                            }
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",
                SuccessUrl = request.SuccessUrl ?? "http://localhost:4200/payments?success=true&session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = request.CancelUrl ?? "http://localhost:4200/payments?canceled=true",
            };

            try
            {
                var service = new SessionService();
                Session session = await service.CreateAsync(options);
                return Ok(new { url = session.Url, sessionId = session.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
