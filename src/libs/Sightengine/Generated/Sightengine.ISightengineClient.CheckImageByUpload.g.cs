#nullable enable

namespace Sightengine
{
    public partial interface ISightengineClient
    {
        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.ImageCheckResponse> CheckImageByUploadAsync(

            global::Sightengine.CheckImageByUploadRequest request,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.AutoSDKHttpResponse<global::Sightengine.ImageCheckResponse>> CheckImageByUploadAsResponseAsync(

            global::Sightengine.CheckImageByUploadRequest request,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="media">
        /// The image file to analyze.
        /// </param>
        /// <param name="medianame">
        /// The image file to analyze.
        /// </param>
        /// <param name="models">
        /// Comma-separated list of detection models to apply.<br/>
        /// Available models: nudity-2.1, gore-2.0, weapon, drugs, violence,<br/>
        /// alcohol, offensive, self-harm, scam, face-attributes, text-content,<br/>
        /// qr-content, genai, type, quality.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.ImageCheckResponse> CheckImageByUploadAsync(
            byte[] media,
            string medianame,
            string models,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="media">
        /// The image file to analyze.
        /// </param>
        /// <param name="medianame">
        /// The image file to analyze.
        /// </param>
        /// <param name="models">
        /// Comma-separated list of detection models to apply.<br/>
        /// Available models: nudity-2.1, gore-2.0, weapon, drugs, violence,<br/>
        /// alcohol, offensive, self-harm, scam, face-attributes, text-content,<br/>
        /// qr-content, genai, type, quality.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.ImageCheckResponse> CheckImageByUploadAsync(
            global::System.IO.Stream media,
            string medianame,
            string models,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="media">
        /// The image file to analyze.
        /// </param>
        /// <param name="medianame">
        /// The image file to analyze.
        /// </param>
        /// <param name="models">
        /// Comma-separated list of detection models to apply.<br/>
        /// Available models: nudity-2.1, gore-2.0, weapon, drugs, violence,<br/>
        /// alcohol, offensive, self-harm, scam, face-attributes, text-content,<br/>
        /// qr-content, genai, type, quality.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.AutoSDKHttpResponse<global::Sightengine.ImageCheckResponse>> CheckImageByUploadAsResponseAsync(
            global::System.IO.Stream media,
            string medianame,
            string models,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="media">
        /// The memory to send as the multipart 'media' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="medianame">
        /// The image file to analyze.
        /// </param>
        /// <param name="models">
        /// Comma-separated list of detection models to apply.<br/>
        /// Available models: nudity-2.1, gore-2.0, weapon, drugs, violence,<br/>
        /// alcohol, offensive, self-harm, scam, face-attributes, text-content,<br/>
        /// qr-content, genai, type, quality.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.ImageCheckResponse> CheckImageByUploadAsync(
            global::System.ReadOnlyMemory<byte> media,
            string medianame,
            string models,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Image (Upload)<br/>
        /// Moderate an uploaded image using one or more detection models.<br/>
        /// Supports nudity, violence, gore, weapons, drugs, alcohol, offensive content,<br/>
        /// self-harm, scam detection, face analysis, text-in-image (OCR), QR codes,<br/>
        /// AI-generated image detection, image type, and quality assessment.
        /// </summary>
        /// <param name="media">
        /// The sequence to send as the multipart 'media' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="medianame">
        /// The image file to analyze.
        /// </param>
        /// <param name="models">
        /// Comma-separated list of detection models to apply.<br/>
        /// Available models: nudity-2.1, gore-2.0, weapon, drugs, violence,<br/>
        /// alcohol, offensive, self-harm, scam, face-attributes, text-content,<br/>
        /// qr-content, genai, type, quality.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Sightengine.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Sightengine.ImageCheckResponse> CheckImageByUploadAsync(
            global::System.Buffers.ReadOnlySequence<byte> media,
            string medianame,
            string models,
            global::Sightengine.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}