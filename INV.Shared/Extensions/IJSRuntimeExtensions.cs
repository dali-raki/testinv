using Microsoft.JSInterop;

namespace INV.Shared.Extensions;

public static class IJSRuntimeExtensions
{
    public static ValueTask OpenInNewTab(this IJSRuntime jsRuntime, string url)
    {
        return jsRuntime.InvokeVoidAsync("openInNewTab", url);
    }
	public static ValueTask OpenPdfFromBase64(this IJSRuntime jsRuntime, string base64)
	{
		return jsRuntime.InvokeVoidAsync("openPdfFromBase64", base64);
	}

}