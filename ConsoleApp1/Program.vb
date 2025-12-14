Imports System
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.IO
Imports System.IO.Pipelines
Imports System.Net.Mime.MediaTypeNames
Imports System.Reflection.Metadata
Imports System.Runtime.InteropServices
Imports System.Windows

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")
    End Sub
End Module<!DOCTYPE html>
<html lang = "en" >
<head>
    <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>ImageCompress Pro - Fast & Free Image Compression Tool</title>
            <meta name="description" content="Free online image compression tool that reduces file size while maintaining quality. Optimize JPG, PNG, and WebP images for web and mobile.">
                <meta name="keywords" content="image compression, optimize images, reduce image size, free image compressor, web image optimizer">
                    <meta name="author" content="ImageCompress Pro">

                        <!-- Open Graph tags for better social sharing -->
                        <meta property="og:title" content="ImageCompress Pro - Free Online Image Compression Tool">
                            <meta property="og:description" content="Compress images instantly in your browser. No uploads to servers, your data stays private.">
                                <meta property="og:type" content="website">

                                    <!-- Favicon -->
                                    <link rel="icon" type="image/x-icon" href="data:image/svg+xml,<svg xmlns=%22http://www.w3.org/2000/svg%22 viewBox=%220 0 100 100%22><text y=%22.9em%22 font-size=%2290%22>🖼️</text></svg>">
    
    <!-- CSS -->
                                        <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        :root {
            --primary-color: #4a6fa5;
            --secondary-color: #166088;
            --accent-color: #20b2aa;
            --light-color: #f8f9fa;
            --dark-color: #333;
            --gray-color: #e9ecef;
            --success-color: #28a745;
            --shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }
        
        body {
            background-color: #f5f7fb;
            color: var(--dark-color);
            line-height: 1.6;
        }
        
        .container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 0 20px;
        }
        
        /* Header */
        header {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            color: white;
            padding: 1.5rem 0;
            box-shadow: var(--shadow);
        }
        
        .header-content {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
        }
        
        .logo {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .logo h1 {
            font-size: 1.8rem;
            font-weight: 700;
        }
        
        .logo-icon {
            font-size: 2rem;
        }
        
        .tagline {
            font-size: 0.9rem;
            opacity: 0.9;
            margin-top: 5px;
        }
        
        /* Main Content */
        .main-content {
            display: grid;
            grid-template-columns: 1fr;
            gap: 30px;
            margin: 30px 0;
        }
        
        @media (min-width: 992px) {
            .main-content {
                grid-template-columns: 2fr 1fr;
            }
        }
        
        /* Compression Tool */
        .compression-tool {
            background: white;
            border-radius: 12px;
            padding: 30px;
            box-shadow: var(--shadow);
        }
        
        .tool-title {
            color: var(--secondary-color);
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid var(--gray-color);
        }
        
        /* Upload Area */
        .upload-area {
            border: 3px dashed var(--primary-color);
            border-radius: 10px;
            padding: 40px 20px;
            text-align: center;
            margin-bottom: 30px;
            background-color: rgba(74, 111, 165, 0.05);
            transition: all 0.3s ease;
            cursor: pointer;
        }
        
        .upload-area:hover {
            background-color: rgba(74, 111, 165, 0.1);
        }
        
        .upload-area.dragover {
            background-color: rgba(74, 111, 165, 0.2);
            border-color: var(--accent-color);
        }
        
        .upload-icon {
            font-size: 3.5rem;
            color: var(--primary-color);
            margin-bottom: 15px;
        }
        
        .upload-text h3 {
            margin-bottom: 10px;
            color: var(--secondary-color);
        }
        
        .upload-text p {
            color: #666;
            margin-bottom: 20px;
        }
        
        .upload-btn {
            background-color: var(--primary-color);
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 50px;
            font-size: 1rem;
            font-weight: 600;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }
        
        .upload-btn:hover {
            background-color: var(--secondary-color);
        }
        
        #fileInput {
            display: none;
        }
        
        /* Compression Controls */
        .compression-controls {
            margin-bottom: 30px;
        }
        
        .control-group {
            margin-bottom: 25px;
        }
        
        .control-label {
            display: block;
            margin-bottom: 10px;
            font-weight: 600;
            color: var(--secondary-color);
        }
        
        .slider-container {
            display: flex;
            align-items: center;
            gap: 15px;
        }
        
        .quality-slider {
            flex-grow: 1;
            height: 8px;
            -webkit-appearance: none;
            appearance: none;
            background: var(--gray-color);
            border-radius: 4px;
            outline: none;
        }
        
        .quality-slider::-webkit-slider-thumb {
            -webkit-appearance: none;
            appearance: none;
            width: 22px;
            height: 22px;
            border-radius: 50%;
            background: var(--primary-color);
            cursor: pointer;
        }
        
        .quality-value {
            font-weight: 700;
            color: var(--primary-color);
            min-width: 40px;
            text-align: center;
        }
        
        .quality-labels {
            display: flex;
            justify-content: space-between;
            margin-top: 5px;
            font-size: 0.85rem;
            color: #777;
        }
        
        .format-select {
            width: 100%;
            padding: 12px;
            border: 2px solid var(--gray-color);
            border-radius: 8px;
            font-size: 1rem;
            color: var(--dark-color);
            background-color: white;
            cursor: pointer;
        }
        
        .format-select:focus {
            border-color: var(--primary-color);
            outline: none;
        }
        
        /* Action Buttons */
        .action-buttons {
            display: flex;
            gap: 15px;
            flex-wrap: wrap;
        }
        
        .btn {
            padding: 14px 30px;
            border: none;
            border-radius: 8px;
            font-size: 1rem;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            flex: 1;
            min-width: 150px;
            text-align: center;
        }
        
        .btn-compress {
            background-color: var(--accent-color);
            color: white;
        }
        
        .btn-compress:hover {
            background-color: #1a9c95;
        }
        
        .btn-reset {
            background-color: var(--gray-color);
            color: var(--dark-color);
        }
        
        .btn-reset:hover {
            background-color: #d8dde3;
        }
        
        /* Results Section */
        .results-section {
            display: none;
            margin-top: 30px;
            padding-top: 25px;
            border-top: 2px solid var(--gray-color);
        }
        
        .results-title {
            color: var(--secondary-color);
            margin-bottom: 20px;
        }
        
        .image-comparison {
            display: grid;
            grid-template-columns: 1fr;
            gap: 20px;
            margin-bottom: 25px;
        }
        
        @media (min-width: 768px) {
            .image-comparison {
                grid-template-columns: 1fr 1fr;
            }
        }
        
        .image-container {
            border-radius: 8px;
            overflow: hidden;
            box-shadow: var(--shadow);
        }
        
        .image-container img {
            width: 100%;
            height: auto;
            display: block;
        }
        
        .image-info {
            background-color: var(--light-color);
            padding: 15px;
            text-align: center;
        }
        
        .image-info h4 {
            margin-bottom: 10px;
            color: var(--secondary-color);
        }
        
        .stats {
            display: flex;
            justify-content: space-around;
            margin-top: 15px;
        }
        
        .stat {
            text-align: center;
        }
        
        .stat-value {
            font-weight: 700;
            font-size: 1.2rem;
            color: var(--primary-color);
        }
        
        .stat-label {
            font-size: 0.85rem;
            color: #666;
        }
        
        .savings {
            background-color: rgba(40, 167, 69, 0.1);
            padding: 10px;
            border-radius: 8px;
            text-align: center;
            margin-top: 15px;
            font-weight: 600;
            color: var(--success-color);
        }
        
        .download-btn {
            background-color: var(--success-color);
            color: white;
            width: 100%;
            padding: 15px;
            margin-top: 20px;
        }
        
        .download-btn:hover {
            background-color: #218838;
        }
        
        /* Sidebar */
        .sidebar {
            display: flex;
            flex-direction: column;
            gap: 30px;
        }
        
        /* Ad Spaces */
        .ad-space {
            background-color: white;
            border-radius: 12px;
            padding: 20px;
            box-shadow: var(--shadow);
            text-align: center;
            min-height: 280px;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
        }
        
        .ad-label {
            font-size: 0.8rem;
            color: #999;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 15px;
        }
        
        .ad-placeholder {
            width: 100%;
            height: 250px;
            background-color: var(--gray-color);
            border-radius: 8px;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            color: #777;
            border: 2px dashed #ccc;
        }
        
        .ad-placeholder .ad-icon {
            font-size: 2.5rem;
            margin-bottom: 10px;
        }
        
        /* Instructions */
        .instructions {
            background-color: white;
            border-radius: 12px;
            padding: 25px;
            box-shadow: var(--shadow);
        }
        
        .instructions h3 {
            color: var(--secondary-color);
            margin-bottom: 15px;
        }
        
        .instructions ol {
            padding-left: 20px;
        }
        
        .instructions li {
            margin-bottom: 10px;
        }
        
        /* Footer */
        footer {
            background-color: var(--dark-color);
            color: white;
            padding: 40px 0 20px;
            margin-top: 50px;
        }
        
        .footer-content {
            display: grid;
            grid-template-columns: 1fr;
            gap: 30px;
        }
        
        @media (min-width: 768px) {
            .footer-content {
                grid-template-columns: repeat(3, 1fr);
            }
        }
        
        .footer-section h3 {
            font-size: 1.2rem;
            margin-bottom: 20px;
            color: var(--accent-color);
        }
        
        .footer-section p, .footer-section a {
            color: #bbb;
            font-size: 0.95rem;
        }
        
        .footer-section a:hover {
            color: white;
        }
        
        .copyright {
            text-align: center;
            padding-top: 30px;
            margin-top: 30px;
            border-top: 1px solid #444;
            color: #999;
            font-size: 0.9rem;
        }
        
        /* Loading */
        .loading {
            display: none;
            text-align: center;
            padding: 20px;
        }
        
        .spinner {
            width: 40px;
            height: 40px;
            border: 4px solid rgba(74, 111, 165, 0.2);
            border-top: 4px solid var(--primary-color);
            border-radius: 50%;
            animation: spin 1s linear infinite;
            margin: 0 auto 15px;
        }
        
        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }
    </style>
</head>
<body>
    <!-- Header -->
    <header>
<div Class="container header-content">
            <div Class="logo">
                <div Class="logo-icon">🖼️</div>
                <div>
            <h1> ImageCompress Pro</h1>
                    <div Class="tagline">Fast, secure, browser-based image optimization</div>
                </div>
            </div>
            <div Class="header-ads">
                <!-- Ad Space 1 (Header) -->
                <div Class="ad-space">
                    <div Class="ad-label">Advertisement</div>
                    <div Class="ad-placeholder">
                        <div Class="ad-icon">📢</div>
                        <p> Google AdSense Ad</p>
                        <p> Ad Unit ID: ca-pub-0000000000000000</p>
                    </div>
                </div>
            </div>
        </div>
    </header>
    
    <div Class="container">
        <div Class="main-content">
            <!-- Main Compression Tool -->
            <div Class="compression-tool">
                <h2 Class="tool-title">Image Compression Tool</h2>
                
                <!-- Upload Area -->
                <div Class="upload-area" id="uploadArea">
                    <div Class="upload-icon">📁</div>
                    <div Class="upload-text">
                        <h3> Drop your image here</h3>
                        <p>Or click To browse (JPG, PNG, WebP supported)</p>
                        <button Class="upload-btn" id="browseBtn">Browse Files</button>
                        <input type = "file" id="fileInput" accept="image/*">
                    </div>
                </div>
                
                <!-- Selected File Info -->
                <div id = "fileInfo" style="display: none; margin-bottom: 20px; padding: 15px; background-color: #e7f3ff; border-radius: 8px;">
                    <strong> Selected File:</strong> <span id="fileName"></span> (<span id="fileSize"></span>)
                </div>
                
                <!-- Compression Controls -->
                <div Class="compression-controls">
                    <div Class="control-group">
                        <label Class="control-label">Compression Level (Of Quality)</label>
                        <div Class="slider-container">
                            <input type = "range" min="10" max="100" value="80" Class="quality-slider" id="qualitySlider">
                            <span Class="quality-value" id="qualityValue">80</span>
                        </div>
                        <div Class="quality-labels">
                            <span> Smaller File</span>
                            <span> Better Quality</span>
                        </div>
                    </div>
                    
                    <div Class="control-group">
                        <label Class="control-label">Output Format</label>
                        <select Class="format-select" id="formatSelect">
                            <option value = "jpeg" > JPEG(.jpg)</Option>
                            <option value = "png" > PNG(.png)</Option>
                            <option value = "webp" > WebP(.webp)</Option>
                        </select>
                    </div>
                </div>
                
                <!-- Action Buttons -->
                <div Class="action-buttons">
                    <button Class="btn btn-compress" id="compressBtn">Compress Image</button>
                    <button Class="btn btn-reset" id="resetBtn">Reset</button>
                </div>
                
                <!-- Loading Indicator -->
                <div Class="loading" id="loadingIndicator">
                    <div Class="spinner"></div>
                    <p> Compressing image...</p>
                </div>
                
                <!-- Results Section -->
                <div Class="results-section" id="resultsSection">
                    <h3 Class="results-title">Compression Results</h3>
                    
                    <div Class="image-comparison">
                        <div Class="image-container">
                            <img id = "originalImage" alt="Original image">
                            <div Class="image-info">
                                <h4> Original Image</h4>
                                <div Class="stats">
                                    <div Class="stat">
                                        <div Class="stat-value" id="originalSize">0 KB</div>
                                        <div Class="stat-label">Size</div>
                                    </div>
                                    <div Class="stat">
                                        <div Class="stat-value" id="originalDimensions">0x0</div>
                                        <div Class="stat-label">Dimensions</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <div Class="image-container">
                            <img id = "compressedImage" alt="Compressed image">
                            <div Class="image-info">
                                <h4> Compressed Image</h4>
                                <div Class="stats">
                                    <div Class="stat">
                                        <div Class="stat-value" id="compressedSize">0 KB</div>
                                        <div Class="stat-label">Size</div>
                                    </div>
                                    <div Class="stat">
                                        <div Class="stat-value" id="compressedDimensions">0x0</div>
                                        <div Class="stat-label">Dimensions</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    
                    <div Class="savings" id="savingsInfo">
                        File size reduced by <span id="savingsPercent">0%</span> (<span id="savingsValue">0 KB</span> saved)
                    </div>
                    
                    <button Class="btn download-btn" id="downloadBtn">Download Compressed Image</button>
                </div>
            </div>
            
            <!-- Sidebar -->
            <div Class="sidebar">
                <!-- Ad Space 2 (Sidebar Top) -->
                <div Class="ad-space">
                    <div Class="ad-label">Advertisement</div>
                    <div Class="ad-placeholder">
                        <div Class="ad-icon">📈</div>
                        <p> Google AdSense Ad</p>
                        <p> Ad Unit ID: ca-pub-0000000000000001</p>
                    </div>
                </div>
                
                <!-- Instructions -->
                <div Class="instructions">
                    <h3> How To Use</h3>
                    <ol>
                                                                                                                                                                                                                                                <li>Select an image by clicking the upload area Or dragging And dropping</li>
                        <li> Adjust the compression level Using the slider</li>
                        <li> Choose your preferred output format</li>
                        <li> Click "Compress Image" To optimize your image</li>
                        <li> Download the compressed version</li>
                    </ol>
                    <p> <strong> Note : </strong> All processing happens in your browser. Your images are never uploaded to any server.</p>
                </div>
                
                <!-- Ad Space 3 (Sidebar Bottom) -->
                <div Class="ad-space">
                    <div Class="ad-label">Advertisement</div>
                    <div Class="ad-placeholder">
                        <div Class="ad-icon">💰</div>
                        <p> Google AdSense Ad</p>
                        <p> Ad Unit ID: ca-pub-0000000000000002</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Footer -->
    <footer>
                                                                                                                                                                                                                                                                <div Class="container">
            <div Class="footer-content">
                <div Class="footer-section">
                    <h3> About ImageCompress Pro</h3>
                    <p> A free, browser-based image compression tool that helps reduce image file sizes without compromising quality. Perfect For web developers, photographers, And content creators.</p>
                </div>
                
                <div Class="footer-section">
                    <h3> Features</h3>
                    <ul style = "list-style: none;" >
                        <li>✅ No image uploads - process locally</li>
                                                                                                                                                                                                                                                                                <li>✅ Support For JPG, PNG, WebP</li>
                        <li>✅ Adjustable compression level</li>
                        <li>✅ Compare original vs compressed</li>
                        <li>✅ Responsive design</li>
                    </ul>
                </div>
                
                <div Class="footer-section">
                    <h3> SEO Benefits</h3>
                    <p> Optimized images load faster, improving page load times And SEO rankings. Reduce bounce rates And improve user experience With properly compressed images.</p>
                </div>
            </div>
            
            <div Class="copyright">
                <p>&copy; 2023 ImageCompress Pro. All rights reserved. | This tool works entirely In your browser - no images are uploaded To any server.</p>
            </div>
        </div>
    </footer>

    <!-- JavaScript -->
    <script>
        // DOM Elements
        Const uploadArea = document.getElementById('uploadArea');
        const fileInput = document.getElementById('fileInput');
        Const browseBtn = document.getElementById('browseBtn');
        const fileInfo = document.getElementById('fileInfo');
        Const fileName = document.getElementById('fileName');
        const fileSize = document.getElementById('fileSize');
        Const qualitySlider = document.getElementById('qualitySlider');
        const qualityValue = document.getElementById('qualityValue');
        Const formatSelect = document.getElementById('formatSelect');
        const compressBtn = document.getElementById('compressBtn');
        Const resetBtn = document.getElementById('resetBtn');
        const loadingIndicator = document.getElementById('loadingIndicator');
        Const resultsSection = document.getElementById('resultsSection');
        const originalImage = document.getElementById('originalImage');
        Const compressedImage = document.getElementById('compressedImage');
        const originalSize = document.getElementById('originalSize');
        Const compressedSize = document.getElementById('compressedSize');
        const originalDimensions = document.getElementById('originalDimensions');
        Const compressedDimensions = document.getElementById('compressedDimensions');
        const savingsInfo = document.getElementById('savingsInfo');
        Const savingsPercent = document.getElementById('savingsPercent');
        const savingsValue = document.getElementById('savingsValue');
        Const downloadBtn = document.getElementById('downloadBtn');
        
        // Variables
        let originalFile = null;
        let originalImageData = null;
        let compressedImageData = null;
        let compressedBlob = null;
        
        // Event Listeners
        browseBtn.addEventListener('click', () => fileInput.click());
        fileInput.addEventListener('change', handleFileSelect);
        uploadArea.addEventListener('dragover', handleDragOver);
        uploadArea.addEventListener('dragleave', handleDragLeave);
        uploadArea.addEventListener('drop', handleDrop);
        qualitySlider.addEventListener('input', updateQualityValue);
        compressBtn.addEventListener('click', compressImage);
        resetBtn.addEventListener('click', resetTool);
        downloadBtn.addEventListener('click', downloadCompressedImage);
        
        // Functions
        Function handleFileSelect(e) {
            Const file = e.target.files[0];
            processFile(file);
        }

        Function handleDragOver(e) {
            e.preventDefault();
            uploadArea.classList.add('dragover');
        }

        Function handleDragLeave(e) {
            e.preventDefault();
            uploadArea.classList.remove('dragover');
        }

        Function handleDrop(e) {
            e.preventDefault();
            uploadArea.classList.remove('dragover');

                                                                                                                                                                                                                                                                                            Const file = e.dataTransfer.files[0];
            processFile(file);
        }

        Function processFile(file) {
            If (!file || !file.type.match('image.*')) {
                alert('Please select a valid image file (JPG, PNG, WebP).');
                return;
            }
            
            originalFile = file;
            
            // Display file info
            fileName.textContent = file.name;
            fileSize.textContent = formatFileSize(file.size);
            fileInfo.style.display = 'block';
            
            // Load And display original image
            Const reader = New FileReader();
            reader.onload = Function(e) {
                originalImage.src = e.target.result;
                originalImageData = e.target.result;
                
                // Get image dimensions
                Const img = New Image();
                img.onload = Function() {
                    originalDimensions.textContent = `${img.width} × ${img.height}`;
                };
                img.src = e.target.result;
            };
            reader.readAsDataURL(file);
            
            // Reset results section
            resultsSection.style.display = 'none';
        }

        Function updateQualityValue() {
            qualityValue.textContent = qualitySlider.value;
        }

        Function compressImage() {
            If (!originalFile) Then {
                alert('Please select an image first.');
                return;
            }
            
            // Show loading indicator
            loadingIndicator.style.display = 'block';
            resultsSection.style.display = 'none';
            
            // Simulate compression delay for better UX
            setTimeout(performCompression, 500);
        }

        Function performCompression() {
            Const quality = parseInt(qualitySlider.value) / 100;
            Const format = formatSelect.value;
            
            // Create a canvas element
            Const canvas = document.createElement('canvas');
            const ctx = canvas.getContext('2d');
            
            // Load the image
            Const img = New Image();
            img.onload = Function() {
                // Set canvas dimensions to image dimensions
                canvas.width = img.width;
                canvas.height = img.height;
                
                // Draw image on canvas
                ctx.drawImage(img, 0, 0);
                
                // Get compressed data URL
                let mimeType;
                switch(format) {
                    Case 'jpeg': mimeType = 'image/jpeg'; break;
                                                                                                                                                                                                                                                                                            Case 'png': mimeType = 'image/png'; break;
                                                                                                                                                                                                                                                                                            Case 'webp': mimeType = 'image/webp'; break;
                                                                                                                                                                                                                                                                                            Default: mimeType = 'image/jpeg';
                }
                
                Const compressedDataURL = canvas.toDataURL(mimeType, quality);
                compressedImage.src = compressedDataURL;
                compressedImageData = compressedDataURL;
                
                // Convert data URL to Blob to calculate size
                Const byteString = atob(compressedDataURL.split(',')[1]);
                const mimeString = compressedDataURL.split(',')[0].split(':')[1].split(';')[0];
                Const ab = New ArrayBuffer(byteString.length);
                Const ia = New Uint8Array(ab);
                For (let i = 0; i < byteString.length; i++) {
                    ia[i] = byteString.charCodeAt(i);
                }
                compressedBlob = New Blob([ab], {type: mimeType});
                
                // Update UI with results
                updateResultsUI(img.width, img.height);
            };
            
            img.src = originalImageData;
        }

        Function updateResultsUI(width, height) {
            // Hide loading indicator
            loadingIndicator.style.display = 'none';
            
            // Update size information
            originalSize.textContent = formatFileSize(originalFile.size);
            compressedSize.textContent = formatFileSize(compressedBlob.size);
            
            // Update dimensions
            originalDimensions.textContent = `${width} × ${height}`;
            compressedDimensions.textContent = `${width} × ${height}`;
            
            // Calculate And display savings
            Const originalSizeBytes = originalFile.size;
            Const compressedSizeBytes = compressedBlob.size;
            Const savingsBytes = originalSizeBytes - compressedSizeBytes;
            Const savingsPercentValue = ((savingsBytes / originalSizeBytes) * 100).toFixed(1);
            
            savingsPercent.textContent = `${savingsPercentValue}%`;
            savingsValue.textContent = formatFileSize(savingsBytes);
            
            // Show results section
            resultsSection.style.display = 'block';
            
            // Scroll to results
            resultsSection.scrollIntoView({behavior:  'smooth', block: 'nearest' });
        }

        Function resetTool() {
            // Reset file input
            fileInput.value = '';
            originalFile = null;
            originalImageData = null;
            compressedImageData = null;
            compressedBlob = null;
            
            // Reset UI
            fileInfo.style.display = 'none';
            resultsSection.style.display = 'none';
            loadingIndicator.style.display = 'none';
            
            // Reset controls
            qualitySlider.value = 80;
            qualityValue.textContent = '80';
            formatSelect.value = 'jpeg';
            
            // Clear images
            originalImage.src = '';
            compressedImage.src = '';
        }

        Function downloadCompressedImage() {
            If (!compressedBlob) Then {
                alert('No compressed image available. Please compress an image first.');
                return;
            }
            
            // Create download link
            Const url = URL.createObjectURL(compressedBlob);
            Const a = document.createElement('a');
            a.href = url;
            
            // Generate filename
            Const originalName = originalFile.name;
            Const extension = formatSelect.value === 'jpeg' ? 'jpg' : formatSelect.value;
            const compressedName = originalName.replace(/\.[^/.]+$/, "") + `-compressed.${extension}`;
            a.download = compressedName;
            
            // Trigger download
            document.body.appendChild(a);
            a.click();
            
            // Cleanup
            setTimeout(() >= {
                document.body.removeChild(a);
                URL.revokeObjectURL(url);
            }, 100);
        }

        Function formatFileSize(bytes) {
            If (bytes === 0) Then Return '0 Bytes';
            
            Const k = 1024;
            Const sizes = ['Bytes', 'KB', 'MB', 'GB'];
            Const i = Math.floor(Math.log(bytes) / Math.log(k));
            
            Return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
        }
        
        // Initialize quality value display
        updateQualityValue();
    </script>
</body>
</html>
