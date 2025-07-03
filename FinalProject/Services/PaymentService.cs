using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Host;
using Newtonsoft.Json;
using System.Text;
using FinalProject.ViewModels;
using FinalProject.Enums;
using FinalProject.Exceptions;
using FinalProject.DataAccesLayer;

namespace FinalProject.Services;

public class PaymentService
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IConfiguration _configuration;
    private readonly PaymentConfigurationVM _paymentConfigurationVM;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IUrlHelper _urlHelper;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly AppDbContext _context;


    public PaymentService(IWebHostEnvironment webHostEnvironment, IConfiguration configuration, IUrlHelperFactory urlHelperFactory, IActionContextAccessor actionContextAccessor, IHttpContextAccessor contextAccessor, IHttpClientFactory httpClientFactory, AppDbContext context)
    {
        _webHostEnvironment = webHostEnvironment;
        _configuration = configuration;
        _paymentConfigurationVM = _configuration.GetSection("PaymentSettings").Get<PaymentConfigurationVM>() ?? new();
        _urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext ?? new());
        _contextAccessor = contextAccessor;
        _httpClientFactory = httpClientFactory;
        _context = context;
    }

    public async Task<bool> CheckPaymentAsync(PaymentCheckVM vm)
    {
        var subcription = await _context.UserSubscriptions.FirstOrDefaultAsync(x => x.PaymentId == vm.ID && x.Token==vm.Token);

        if (subcription is null)
            throw new NotFoundException();

        if (vm.STATUS == PaymentStatuses.FullyPaid)
        {
            subcription.IsPaid = true;
            await _context.SaveChangesAsync();
        }

        return vm.STATUS == PaymentStatuses.FullyPaid;
    }

    public async Task<PaymentResponseVM> CreateAsync(PaymentCreateVM vm)
    {
        string confirmToken = Guid.NewGuid().ToString();

        UrlActionContext context = new()
        {
            Action = "CheckPayment",
            Controller = "UserSubscription",
            Values = new { Token = confirmToken },
            Protocol = _contextAccessor.HttpContext?.Request.Scheme
        };

        var redirectUrl = _urlHelper.Action(context);


        string amount = vm.Amount.ToString().Replace(',', '.');


        string requestBody = $@"
    {{
        ""order"": {{
            ""typeRid"": ""Order_SMS"",
            ""amount"": {amount},
            ""currency"": ""USD"",
            ""language"": ""az"",
            ""description"": ""{vm.Description}"",
            ""hppRedirectUrl"": ""{redirectUrl}"",
            ""hppCofCapturePurposes"": [""Cit""]
        }}
    }}";

        var httpClient = _httpClientFactory.CreateClient("KapitalBankClient");
        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_paymentConfigurationVM.Username}:{_paymentConfigurationVM.Password}"));
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);


        var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(_paymentConfigurationVM.BaseUrl, content);

        if (!response.IsSuccessStatusCode)
            throw new Exception(response.StatusCode.ToString());

        var responseContent = await response.Content.ReadAsStringAsync();

        var result = JsonConvert.DeserializeObject<PaymentResponseVM>(responseContent) ?? new();

        result.Token = confirmToken;

        return result;
    }


    public async Task<string> GetUserPhoto()
    {

        
        return "";
    }
}
