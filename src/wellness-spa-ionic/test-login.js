const puppeteer = require('puppeteer');

async function testLogin() {
    const browser = await puppeteer.launch({ 
        headless: false,
        args: ['--no-sandbox', '--disable-setuid-sandbox']
    });
    
    try {
        const page = await browser.newPage();
        
        // Set viewport for mobile testing
        await page.setViewport({ width: 375, height: 667 });
        
        console.log('Testing Ionic Login Functionality...');
        
        // Test URLs in order of preference
        const testUrls = [
            'http://172.20.240.1/schedulerappio',
            'http://172.20.240.1:8100',  // Default Ionic serve port
            'http://localhost:8100'       // Fallback for local development
        ];
        
        let currentUrl = null;
        
        for (const url of testUrls) {
            try {
                console.log(`Trying to navigate to: ${url}`);
                await page.goto(url, { waitUntil: 'networkidle2', timeout: 10000 });
                currentUrl = url;
                console.log(`✅ Successfully connected to: ${url}`);
                break;
            } catch (error) {
                console.log(`❌ Failed to connect to: ${url} - ${error.message}`);
                continue;
            }
        }
        
        if (!currentUrl) {
            console.log('❌ Could not connect to any Ionic app URL');
            console.log('Please ensure the Ionic app is running on one of the test URLs');
            return;
        }
        
        // Take initial screenshot
        await page.screenshot({ path: 'screenshots/01-initial-load.png', fullPage: true });
        console.log('📸 Screenshot saved: 01-initial-load.png');
        
        // Check if we're on the login page or need to navigate
        const currentPath = new URL(page.url()).pathname;
        console.log(`Current path: ${currentPath}`);
        
        if (!currentPath.includes('login')) {
            console.log('Not on login page, trying to navigate...');
            try {
                await page.goto(`${currentUrl}/login`, { waitUntil: 'networkidle2' });
            } catch (error) {
                console.log('Could not navigate to login page, checking current page for login form...');
            }
        }
        
        // Wait for login form elements
        console.log('Looking for login form elements...');
        
        try {
            // Wait for email input
            await page.waitForSelector('input[type="email"], ion-input[type="email"], #email', { timeout: 5000 });
            console.log('✅ Email input found');
            
            // Wait for password input  
            await page.waitForSelector('input[type="password"], ion-input[type="password"], #password', { timeout: 5000 });
            console.log('✅ Password input found');
            
            // Wait for submit button
            await page.waitForSelector('button[type="submit"], ion-button[type="submit"], .login-button', { timeout: 5000 });
            console.log('✅ Submit button found');
            
        } catch (error) {
            console.log('❌ Login form elements not found:', error.message);
            await page.screenshot({ path: 'screenshots/02-form-not-found.png', fullPage: true });
            return;
        }
        
        // Take screenshot of login form
        await page.screenshot({ path: 'screenshots/03-login-form.png', fullPage: true });
        console.log('📸 Screenshot saved: 03-login-form.png');
        
        // Check if form is pre-filled (as per the code)
        const emailValue = await page.$eval('input[type="email"], ion-input[type="email"] input, #email', 
            el => el.value || el.getAttribute('ng-reflect-model') || '').catch(() => '');
        const passwordValue = await page.$eval('input[type="password"], ion-input[type="password"] input, #password', 
            el => el.value || el.getAttribute('ng-reflect-model') || '').catch(() => '');
            
        console.log(`Email field value: "${emailValue}"`);
        console.log(`Password field value: "${passwordValue.length > 0 ? '*'.repeat(passwordValue.length) : 'empty'}"`);
        
        // Fill in credentials if not pre-filled
        const testEmail = 'bolao@eminenttechnology.com';
        const testPassword = '2Bad4y0u!';
        
        if (!emailValue.includes('@')) {
            console.log('Filling email field...');
            await page.type('input[type="email"], ion-input[type="email"] input, #email', testEmail);
        }
        
        if (passwordValue.length === 0) {
            console.log('Filling password field...');
            await page.type('input[type="password"], ion-input[type="password"] input, #password', testPassword);
        }
        
        // Take screenshot before submitting
        await page.screenshot({ path: 'screenshots/04-before-submit.png', fullPage: true });
        console.log('📸 Screenshot saved: 04-before-submit.png');
        
        // Set up network monitoring
        const networkLogs = [];
        page.on('response', response => {
            if (response.url().includes('schedulerapi') || response.url().includes('login') || response.url().includes('auth')) {
                networkLogs.push({
                    url: response.url(),
                    status: response.status(),
                    statusText: response.statusText(),
                    headers: response.headers()
                });
                console.log(`📡 API Response: ${response.status()} ${response.url()}`);
            }
        });
        
        page.on('requestfailed', request => {
            if (request.url().includes('schedulerapi') || request.url().includes('login') || request.url().includes('auth')) {
                console.log(`❌ Request Failed: ${request.url()} - ${request.failure().errorText}`);
            }
        });
        
        // Monitor console logs for debugging
        page.on('console', msg => {
            if (msg.type() === 'error') {
                console.log(`🔴 Console Error: ${msg.text()}`);
            } else if (msg.text().includes('API') || msg.text().includes('auth') || msg.text().includes('login')) {
                console.log(`🔍 Console Log: ${msg.text()}`);
            }
        });
        
        // Submit the form
        console.log('Submitting login form...');
        await page.click('button[type="submit"], ion-button[type="submit"], .login-button');
        
        // Wait for navigation or response
        try {
            await page.waitForNavigation({ waitUntil: 'networkidle2', timeout: 10000 });
            console.log('✅ Navigation occurred after login');
        } catch (error) {
            console.log('⚠️ No navigation detected, checking for other changes...');
        }
        
        // Wait a bit for any async operations
        await page.waitForTimeout(3000);
        
        // Take screenshot after submit
        await page.screenshot({ path: 'screenshots/05-after-submit.png', fullPage: true });
        console.log('📸 Screenshot saved: 05-after-submit.png');
        
        // Check current URL and page state
        const finalUrl = page.url();
        console.log(`Final URL: ${finalUrl}`);
        
        // Check for success indicators
        const pageContent = await page.content();
        const hasSuccessMessage = pageContent.includes('Welcome') || pageContent.includes('Dashboard') || pageContent.includes('Home');
        const hasErrorMessage = pageContent.includes('error') || pageContent.includes('failed') || pageContent.includes('invalid');
        
        // Check localStorage for JWT token
        const jwtToken = await page.evaluate(() => localStorage.getItem('jwt_token'));
        const userData = await page.evaluate(() => localStorage.getItem('user_data'));
        
        console.log('\n=== LOGIN TEST RESULTS ===');
        console.log(`URL Change: ${currentUrl} → ${finalUrl}`);
        console.log(`JWT Token Stored: ${jwtToken ? '✅ Yes' : '❌ No'}`);
        console.log(`User Data Stored: ${userData ? '✅ Yes' : '❌ No'}`);
        console.log(`Success Indicators: ${hasSuccessMessage ? '✅ Found' : '❌ Not found'}`);
        console.log(`Error Indicators: ${hasErrorMessage ? '⚠️ Found' : '✅ None found'}`);
        
        // Network requests summary
        console.log('\n=== NETWORK REQUESTS ===');
        if (networkLogs.length > 0) {
            networkLogs.forEach(log => {
                console.log(`${log.status} - ${log.url}`);
            });
        } else {
            console.log('No API requests detected');
        }
        
        // Save network logs to file
        require('fs').writeFileSync('network-logs.json', JSON.stringify(networkLogs, null, 2));
        console.log('📋 Network logs saved to: network-logs.json');
        
        console.log('\n=== TEST COMPLETE ===');
        
    } catch (error) {
        console.error('❌ Test failed:', error);
        await page.screenshot({ path: 'screenshots/error.png', fullPage: true });
    } finally {
        await browser.close();
    }
}

// Create screenshots directory
require('fs').mkdirSync('screenshots', { recursive: true });

// Run the test
testLogin().catch(console.error);