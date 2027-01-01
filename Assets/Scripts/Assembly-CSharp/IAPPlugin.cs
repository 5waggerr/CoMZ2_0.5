using System.Runtime.InteropServices;
using System.Text;

public class IAPPlugin
{
    public enum Status
    {
        kUserCancel = -2,
        kError = -1,
        kBuying = 0,
        kSuccess = 1
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern void PurchaseAddProductId(string productId);

	[DllImport("__Internal")]
	protected static extern void PurchaseLoadProductInfo();

	[DllImport("__Internal")]
	protected static extern bool PurchaseGetProductInfoCurrency(string productId, [Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder currency);

	[DllImport("__Internal")]
	protected static extern bool PurchaseGetProductInfoPrice(string productId, ref float price);

	[DllImport("__Internal")]
	protected static extern void PurchaseProduct(string productId, string productCount);

	[DllImport("__Internal")]
	protected static extern int PurchaseStatus();

	[DllImport("__Internal")]
	protected static extern void PurchaseGetTransactionIdentifier([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder buffer);

	[DllImport("__Internal")]
	protected static extern void PurchaseGetTransactionReceipt([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder buffer);

	[DllImport("__Internal")]
	protected static extern void RestoreProduct();

	[DllImport("__Internal")]
	protected static extern int RestoreStatus();

	[DllImport("__Internal")]
	protected static extern void RestoreGetProductId([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder productId);
#endif

    // 0xe60bc
    public static void AddProductId(string productId)
    {
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseAddProductId(productId);
#endif
    }

    // 0xe60f0
    public static void LoadProductInfo()
    {
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseLoadProductInfo();
#endif
    }

    // 0xe6118
    public static string GetProductInfoCurrency(string productId)
    {
        string result = string.Empty;
        StringBuilder stringBuilder = new StringBuilder(256);
#if UNITY_IOS && !UNITY_EDITOR
		if (PurchaseGetProductInfoCurrency(productId, stringBuilder))
		{
			result = stringBuilder.ToString();
		}
#endif
        return result;
    }

    // 0xe61a8
    public static float GetProductInfoPrice(string productId)
    {
        float price = 0f;
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseGetProductInfoPrice(productId, ref price);
#endif
        return price;
    }

    // 0xe6220
    public static void NowPurchaseProduct(string productId, string productCount)
    {
        if (MiscPlugin.IsIAPCrack())
        {
            UnityEngine.Debug.Log("IsIAPCrack!!!!!!");
            return;
        }
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseProduct(productId, productCount);
#endif
    }

    // 0xe6280
    public static int GetPurchaseStatus()
    {
        if (MiscPlugin.IsIAPCrack())
        {
            return -3;
        }
#if UNITY_IOS && !UNITY_EDITOR
		return PurchaseStatus();
#else
        return -1;
#endif
    }

    // 0xe62c4
    public static string GetTransactionIdentifier()
    {
        StringBuilder stringBuilder = new StringBuilder(4096);
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseGetTransactionIdentifier(stringBuilder);
#endif
        return stringBuilder.ToString();
    }

    // 0xe633c
    public static string GetTransactionReceipt()
    {
        StringBuilder stringBuilder = new StringBuilder(4096);
#if UNITY_IOS && !UNITY_EDITOR
		PurchaseGetTransactionReceipt(stringBuilder);
#endif
        return stringBuilder.ToString();
    }

    // 0xe63b4
    public static void DoRestoreProduct()
    {
#if UNITY_IOS && !UNITY_EDITOR
		RestoreProduct();
#endif
    }

    // 0xe63dc
    public static int DoRestoreStatus()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return RestoreStatus();
#else
        return -1;
#endif
    }

    // 0xe6404
    public static string[] DoRestoreGetProductId()
    {
        StringBuilder stringBuilder = new StringBuilder(1024);
#if UNITY_IOS && !UNITY_EDITOR
		RestoreGetProductId(stringBuilder);
#endif
        return stringBuilder.ToString().Split(new char[] { '|' });
    }
}