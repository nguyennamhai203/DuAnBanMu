using Microsoft.AspNetCore.Http;
using Shop_Models.Heplers;
using Shop_Models.ViewModels.VNPay;
using System.Globalization;

namespace WebApp.Services.IServices;

public class VNPayService : IVNPayService
{
    private readonly IConfiguration _configuration;

    public VNPayService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // Giữ lại method cũ để tương thích với những nơi đã gọi tên CreatePaymentUrl2.
    public string CreatePaymentUrl2(HttpContext context, VNPaymentRequestModel model)
        => CreatePaymentUrl(context, model);

    public string CreatePaymentUrl(HttpContext context, VNPaymentRequestModel model)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(model);

        var tmnCode = GetRequiredSetting("VNPay:TmnCode");
        var hashSecret = GetRequiredSetting("VNPay:HashSecret");
        var baseUrl = GetRequiredSetting("VNPay:BaseUrl");
        var returnUrl = GetRequiredSetting("VNPay:PaymentBackUrl");

        if (string.IsNullOrWhiteSpace(model.OrderId))
        {
            throw new ArgumentException("Mã đơn hàng không được để trống.", nameof(model));
        }

        if (model.Amount <= 0 || double.IsNaN(model.Amount) || double.IsInfinity(model.Amount))
        {
            throw new ArgumentOutOfRangeException(nameof(model), "Số tiền thanh toán phải lớn hơn 0.");
        }

        var vnpay = new VnPayLibrary();
        vnpay.AddRequestData("vnp_Version", _configuration["VNPay:Version"] ?? "2.1.0");
        vnpay.AddRequestData("vnp_Command", _configuration["VNPay:Command"] ?? "pay");
        vnpay.AddRequestData("vnp_TmnCode", tmnCode);
        vnpay.AddRequestData(
            "vnp_Amount",
            ((long)Math.Round((decimal)model.Amount * 100m, 0, MidpointRounding.AwayFromZero))
                .ToString(CultureInfo.InvariantCulture));
        vnpay.AddRequestData("vnp_CreateDate", model.CreatedDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
        vnpay.AddRequestData("vnp_CurrCode", _configuration["VNPay:CurrCode"] ?? "VND");
        vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress(context));
        vnpay.AddRequestData("vnp_Locale", _configuration["VNPay:Locale"] ?? "vn");
        vnpay.AddRequestData("vnp_OrderInfo", string.IsNullOrWhiteSpace(model.Description)
            ? $"Thanh toán cho đơn hàng: {model.OrderId}"
            : model.Description);
        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
        vnpay.AddRequestData("vnp_TxnRef", model.OrderId);

        return vnpay.CreateRequestUrl(baseUrl, hashSecret);
    }

    public VnPaymentResponseModel PaymentExcute(IQueryCollection collections)
    {
        ArgumentNullException.ThrowIfNull(collections);

        var secureHash = collections["vnp_SecureHash"].ToString();
        var hashSecret = _configuration["VNPay:HashSecret"];
        if (string.IsNullOrWhiteSpace(secureHash) || string.IsNullOrWhiteSpace(hashSecret))
        {
            return new VnPaymentResponseModel { Success = false };
        }

        var vnpay = new VnPayLibrary();
        foreach (var (key, value) in collections)
        {
            if (!string.IsNullOrWhiteSpace(key) && key.StartsWith("vnp_", StringComparison.Ordinal))
            {
                vnpay.AddResponseData(key, value.ToString());
            }
        }

        if (!vnpay.ValidateSignature(secureHash, hashSecret))
        {
            return new VnPaymentResponseModel { Success = false };
        }

        var transactionId = vnpay.GetResponseData("vnp_TransactionNo");
        var responseCode = vnpay.GetResponseData("vnp_ResponseCode");
        var orderInfo = vnpay.GetResponseData("vnp_OrderInfo");
        var orderId = vnpay.GetResponseData("vnp_TxnRef");

        return new VnPaymentResponseModel
        {
            Success = responseCode == "00",
            PaymentMethod = "VnPay",
            OrderDescription = orderInfo,
            OrderId = orderId,
            TransactionId = transactionId,
            Token = secureHash,
            VnPayResponseCode = responseCode
        };
    }

    private string GetRequiredSetting(string key)
    {
        var value = _configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Thiếu cấu hình {key}. Hãy cấu hình bằng User Secrets hoặc biến môi trường.");
        }

        return value;
    }
}
