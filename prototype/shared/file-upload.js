/**
 * File Upload Utility for Receipt Management
 * Handles file uploads for bank transfer receipts and other documents
 */

class FileUploader {
    constructor(options = {}) {
        this.maxFileSize = options.maxFileSize || 5 * 1024 * 1024; // 5MB default
        this.allowedTypes = options.allowedTypes || ['image/jpeg', 'image/png', 'image/jpg', 'application/pdf'];
        this.uploadEndpoint = options.uploadEndpoint || '/api/v1/files/upload';
        this.apiClient = options.apiClient || window.apiClient;
    }

    /**
     * Create a file upload component
     */
    createFileUpload(container, options = {}) {
        const uploadContainer = document.createElement('div');
        uploadContainer.className = 'file-upload-container';
        uploadContainer.innerHTML = `
            <div class="file-upload-area" id="file-upload-area">
                <div class="file-upload-content">
                    <div class="file-upload-icon">📄</div>
                    <div class="file-upload-text">
                        <strong>Drop files here or click to browse</strong>
                        <p>Supported formats: JPG, PNG, PDF (Max 5MB)</p>
                    </div>
                </div>
                <input type="file" id="file-input" accept="image/*,.pdf" multiple style="display: none;">
            </div>
            <div class="file-upload-progress" id="upload-progress" style="display: none;">
                <div class="progress-bar">
                    <div class="progress-fill" id="progress-fill"></div>
                </div>
                <div class="progress-text" id="progress-text">Uploading...</div>
            </div>
            <div class="uploaded-files" id="uploaded-files"></div>
        `;

        // Add styles
        this.addStyles();

        // Add event listeners
        this.setupEventListeners(uploadContainer);

        container.appendChild(uploadContainer);
        return uploadContainer;
    }

    /**
     * Add CSS styles for file upload component
     */
    addStyles() {
        if (document.getElementById('file-upload-styles')) return;

        const style = document.createElement('style');
        style.id = 'file-upload-styles';
        style.textContent = `
            .file-upload-container {
                margin: 1rem 0;
            }
            
            .file-upload-area {
                border: 2px dashed var(--border-medium);
                border-radius: var(--radius-md);
                padding: 2rem;
                text-align: center;
                transition: all 0.3s ease;
                background-color: var(--bg-tertiary);
                cursor: pointer;
            }
            
            .file-upload-area:hover {
                border-color: var(--primary-500);
                background-color: var(--primary-50);
            }
            
            .file-upload-area.dragover {
                border-color: var(--primary-500);
                background-color: var(--primary-50);
                transform: scale(1.02);
            }
            
            .file-upload-icon {
                font-size: 3rem;
                margin-bottom: 1rem;
            }
            
            .file-upload-text strong {
                color: var(--gray-700);
                font-size: 1.1rem;
            }
            
            .file-upload-text p {
                color: var(--gray-500);
                font-size: 0.9rem;
                margin-top: 0.5rem;
            }
            
            .file-upload-progress {
                margin-top: 1rem;
                padding: 1rem;
                background-color: var(--bg-primary);
                border-radius: var(--radius-md);
                border: 1px solid var(--border-light);
            }
            
            .progress-bar {
                width: 100%;
                height: 8px;
                background-color: var(--gray-200);
                border-radius: 4px;
                overflow: hidden;
                margin-bottom: 0.5rem;
            }
            
            .progress-fill {
                height: 100%;
                background: linear-gradient(90deg, var(--primary-500), var(--accent-500));
                transition: width 0.3s ease;
                width: 0%;
            }
            
            .progress-text {
                font-size: 0.9rem;
                color: var(--gray-600);
                text-align: center;
            }
            
            .uploaded-files {
                margin-top: 1rem;
            }
            
            .uploaded-file {
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding: 0.75rem;
                background-color: var(--bg-primary);
                border: 1px solid var(--border-light);
                border-radius: var(--radius-md);
                margin-bottom: 0.5rem;
            }
            
            .uploaded-file-info {
                display: flex;
                align-items: center;
                gap: 0.5rem;
            }
            
            .uploaded-file-icon {
                font-size: 1.5rem;
            }
            
            .uploaded-file-details {
                flex: 1;
            }
            
            .uploaded-file-name {
                font-weight: 500;
                color: var(--gray-700);
            }
            
            .uploaded-file-size {
                font-size: 0.8rem;
                color: var(--gray-500);
            }
            
            .uploaded-file-actions {
                display: flex;
                gap: 0.5rem;
            }
            
            .file-action-btn {
                padding: 0.25rem 0.5rem;
                border: none;
                border-radius: var(--radius-sm);
                cursor: pointer;
                font-size: 0.8rem;
                transition: all 0.2s ease;
            }
            
            .file-action-btn.view {
                background-color: var(--info-500);
                color: white;
            }
            
            .file-action-btn.delete {
                background-color: var(--error-500);
                color: white;
            }
            
            .file-action-btn:hover {
                transform: translateY(-1px);
                box-shadow: var(--shadow-sm);
            }
            
            .file-upload-error {
                color: var(--error-500);
                background-color: var(--error-50);
                border: 1px solid var(--error-200);
                padding: 0.75rem;
                border-radius: var(--radius-md);
                margin-top: 1rem;
                font-size: 0.9rem;
            }
        `;
        document.head.appendChild(style);
    }

    /**
     * Setup event listeners for file upload
     */
    setupEventListeners(container) {
        const uploadArea = container.querySelector('#file-upload-area');
        const fileInput = container.querySelector('#file-input');

        // Click to browse
        uploadArea.addEventListener('click', () => {
            fileInput.click();
        });

        // File input change
        fileInput.addEventListener('change', (e) => {
            this.handleFiles(e.target.files, container);
        });

        // Drag and drop
        uploadArea.addEventListener('dragover', (e) => {
            e.preventDefault();
            uploadArea.classList.add('dragover');
        });

        uploadArea.addEventListener('dragleave', () => {
            uploadArea.classList.remove('dragover');
        });

        uploadArea.addEventListener('drop', (e) => {
            e.preventDefault();
            uploadArea.classList.remove('dragover');
            this.handleFiles(e.dataTransfer.files, container);
        });
    }

    /**
     * Handle file selection and upload
     */
    async handleFiles(files, container) {
        const validFiles = [];
        const errors = [];

        // Validate files
        Array.from(files).forEach(file => {
            if (!this.allowedTypes.includes(file.type)) {
                errors.push(`${file.name}: Invalid file type. Supported: JPG, PNG, PDF`);
                return;
            }

            if (file.size > this.maxFileSize) {
                errors.push(`${file.name}: File too large. Max size: ${this.formatFileSize(this.maxFileSize)}`);
                return;
            }

            validFiles.push(file);
        });

        // Show errors if any
        if (errors.length > 0) {
            this.showErrors(errors, container);
        }

        // Upload valid files
        if (validFiles.length > 0) {
            await this.uploadFiles(validFiles, container);
        }
    }

    /**
     * Upload files to server
     */
    async uploadFiles(files, container) {
        const progressContainer = container.querySelector('#upload-progress');
        const progressFill = container.querySelector('#progress-fill');
        const progressText = container.querySelector('#progress-text');
        const uploadedFilesContainer = container.querySelector('#uploaded-files');

        progressContainer.style.display = 'block';

        for (let i = 0; i < files.length; i++) {
            const file = files[i];
            
            try {
                // Show progress
                const progress = ((i + 1) / files.length) * 100;
                progressFill.style.width = progress + '%';
                progressText.textContent = `Uploading ${file.name}... (${i + 1}/${files.length})`;

                // Upload file
                const uploadedFile = await this.uploadSingleFile(file);
                
                // Add to uploaded files list
                this.addUploadedFile(uploadedFile, uploadedFilesContainer);
                
            } catch (error) {
                console.error('Upload failed:', error);
                this.showErrors([`Failed to upload ${file.name}: ${error.message}`], container);
            }
        }

        // Hide progress
        progressContainer.style.display = 'none';
    }

    /**
     * Upload a single file
     */
    async uploadSingleFile(file) {
        // Create FormData
        const formData = new FormData();
        formData.append('file', file);
        formData.append('type', 'receipt');

        try {
            // For now, simulate upload since we don't have real endpoint
            await new Promise(resolve => setTimeout(resolve, 1000));
            
            // In real implementation, this would be:
            // const response = await this.apiClient.uploadFile(formData);
            
            // Return mock response
            return {
                id: 'file_' + Date.now(),
                filename: file.name,
                originalName: file.name,
                size: file.size,
                type: file.type,
                url: URL.createObjectURL(file), // Temporary URL for preview
                uploadedAt: new Date().toISOString()
            };
        } catch (error) {
            throw new Error('Upload failed');
        }
    }

    /**
     * Add uploaded file to the display
     */
    addUploadedFile(file, container) {
        const fileElement = document.createElement('div');
        fileElement.className = 'uploaded-file';
        fileElement.innerHTML = `
            <div class="uploaded-file-info">
                <div class="uploaded-file-icon">${this.getFileIcon(file.type)}</div>
                <div class="uploaded-file-details">
                    <div class="uploaded-file-name">${file.originalName}</div>
                    <div class="uploaded-file-size">${this.formatFileSize(file.size)}</div>
                </div>
            </div>
            <div class="uploaded-file-actions">
                <button class="file-action-btn view" onclick="fileUploader.viewFile('${file.url}')">View</button>
                <button class="file-action-btn delete" onclick="fileUploader.deleteFile('${file.id}', this)">Delete</button>
            </div>
        `;
        container.appendChild(fileElement);
    }

    /**
     * Get file icon based on type
     */
    getFileIcon(type) {
        if (type.startsWith('image/')) return '🖼️';
        if (type === 'application/pdf') return '📄';
        return '📎';
    }

    /**
     * Format file size for display
     */
    formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }

    /**
     * Show upload errors
     */
    showErrors(errors, container) {
        let errorContainer = container.querySelector('.file-upload-error');
        if (!errorContainer) {
            errorContainer = document.createElement('div');
            errorContainer.className = 'file-upload-error';
            container.appendChild(errorContainer);
        }

        errorContainer.innerHTML = errors.map(error => `• ${error}`).join('<br>');
        
        // Hide after 5 seconds
        setTimeout(() => {
            errorContainer.remove();
        }, 5000);
    }

    /**
     * View uploaded file
     */
    viewFile(url) {
        window.open(url, '_blank');
    }

    /**
     * Delete uploaded file
     */
    async deleteFile(fileId, buttonElement) {
        if (confirm('Are you sure you want to delete this file?')) {
            try {
                // In real implementation:
                // await this.apiClient.deleteFile(fileId);
                
                // Remove from UI
                buttonElement.closest('.uploaded-file').remove();
                
            } catch (error) {
                console.error('Delete failed:', error);
                alert('Failed to delete file');
            }
        }
    }
}

// Global instance
const fileUploader = new FileUploader();

// Export for module use
if (typeof module !== 'undefined' && module.exports) {
    module.exports = FileUploader;
}