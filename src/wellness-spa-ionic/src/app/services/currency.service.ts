import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

// Currency configuration interface
export interface CurrencyConfig {
  code: string;
  symbol: string;
  locale: string;
  name: string;
}

// Predefined currency configurations
export const CURRENCY_CONFIGS: { [key: string]: CurrencyConfig } = {
  USD: {
    code: 'USD',
    symbol: '$',
    locale: 'en-US',
    name: 'US Dollar'
  },
  NGN: {
    code: 'NGN', 
    symbol: '₦',
    locale: 'en-NG',
    name: 'Nigerian Naira'
  },
  EUR: {
    code: 'EUR',
    symbol: '€', 
    locale: 'en-EU',
    name: 'Euro'
  },
  GBP: {
    code: 'GBP',
    symbol: '£',
    locale: 'en-GB', 
    name: 'British Pound'
  },
  CAD: {
    code: 'CAD',
    symbol: 'C$',
    locale: 'en-CA',
    name: 'Canadian Dollar'
  },
  AUD: {
    code: 'AUD',
    symbol: 'A$',
    locale: 'en-AU',
    name: 'Australian Dollar'
  },
  ZAR: {
    code: 'ZAR',
    symbol: 'R',
    locale: 'en-ZA',
    name: 'South African Rand'
  },
  INR: {
    code: 'INR',
    symbol: '₹',
    locale: 'en-IN',
    name: 'Indian Rupee'
  }
};

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  private currentCurrencySubject = new BehaviorSubject<CurrencyConfig>(CURRENCY_CONFIGS['NGN']);
  public currentCurrency$ = this.currentCurrencySubject.asObservable();

  constructor() {}

  /**
   * Set the current currency based on tenant settings
   */
  setCurrency(currencyCode: string): void {
    const config = CURRENCY_CONFIGS[currencyCode.toUpperCase()];
    if (config) {
      this.currentCurrencySubject.next(config);
    } else {
      console.warn(`Currency ${currencyCode} not supported, falling back to NGN`);
      this.currentCurrencySubject.next(CURRENCY_CONFIGS['NGN']);
    }
  }

  /**
   * Get current currency configuration
   */
  getCurrentCurrency(): CurrencyConfig {
    return this.currentCurrencySubject.value;
  }

  /**
   * Format price according to current currency settings
   */
  formatPrice(price: number): string {
    const currency = this.getCurrentCurrency();
    
    try {
      return new Intl.NumberFormat(currency.locale, {
        style: 'currency',
        currency: currency.code,
        minimumFractionDigits: 0,
        maximumFractionDigits: 2
      }).format(price);
    } catch (error) {
      // Fallback formatting if Intl.NumberFormat fails
      console.warn(`Failed to format price with ${currency.code}, using fallback`);
      return `${currency.symbol}${price.toFixed(2)}`;
    }
  }

  /**
   * Get currency symbol for current currency
   */
  getCurrencySymbol(): string {
    return this.getCurrentCurrency().symbol;
  }

  /**
   * Get currency code for current currency
   */
  getCurrencyCode(): string {
    return this.getCurrentCurrency().code;
  }

  /**
   * Get list of all supported currencies
   */
  getSupportedCurrencies(): CurrencyConfig[] {
    return Object.values(CURRENCY_CONFIGS);
  }

  /**
   * Check if currency is supported
   */
  isCurrencySupported(currencyCode: string): boolean {
    return CURRENCY_CONFIGS.hasOwnProperty(currencyCode.toUpperCase());
  }
}