// Function to format date and time according to locale
function formattingDateTime(date: Date, locale: string="en-IN"): string {

    return Intl.DateTimeFormat(locale, {
        weekday: 'long',  // Full weekday name
        day: '2-digit',   // Day in 2 digits
        month: 'long',    // Full month name
        year: 'numeric',  // Year
        hour: '2-digit',  // Hour
        minute: '2-digit' // Minutes
    }).format(date);
}

// Sindhi 
console.log("Sindhi: " + formattingDateTime(new Date(), 'sd-PK'));

// English - India
console.log("India: " + formattingDateTime(new Date(), 'en-IN'));

// Arabic - Kuwait
console.log("Kuwait: " + formattingDateTime(new Date(), 'ar-KW'));

// Hindi - India
console.log("Hindi: " + formattingDateTime(new Date(), 'hi-IN'));

// English - USA
console.log("USA: " + formattingDateTime(new Date(), 'en-US'));

// English - UK
console.log("UK: " + formattingDateTime(new Date(), 'en-GB'));

// French - France
console.log("France: " + formattingDateTime(new Date(), 'fr-FR'));

// German - Germany
console.log("Germany: " + formattingDateTime(new Date(), 'de-DE'));

// Japanese - Japan
console.log("Japan: " + formattingDateTime(new Date(), 'ja-JP'));

// Chinese - China
console.log("China: " + formattingDateTime(new Date(), 'zh-CN'));

// Spanish - Spain
console.log("Spain: " + formattingDateTime(new Date(), 'es-ES'));

// Italian - Italy
console.log("Italy: " + formattingDateTime(new Date(), 'it-IT'));


// Tamil - India
console.log("Tamil: " + formattingDateTime(new Date(), 'ta-IN'));

// Marathi - India
console.log("Marathi: " + formattingDateTime(new Date(), 'mr-IN'));

// Korean - South Korea
console.log("Korea: " + formattingDateTime(new Date(), 'ko-KR'));


function currencyformatter(
    value: number,
    locale: string = 'en-IN',
    symbol: string = 'INR'
): string {

    return Intl.NumberFormat(locale, {
        currency: symbol,
        style: 'currency',
        maximumFractionDigits: 2,
        minimumFractionDigits: 2
    }).format(value);

}

console.log(currencyformatter(1200, 'en-US', 'GBP'));
console.log(currencyformatter(1200, 'en-IN', 'INR'));
console.log(currencyformatter(1200, 'en-US', 'USD'));
console.log(currencyformatter(1200, 'de-DE', 'EUR'));
console.log(currencyformatter(1200, 'ja-JP', 'JPY'));