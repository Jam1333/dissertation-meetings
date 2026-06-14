export const utcStringToLocalDateTime = (utcString: string) => {
    // If the string doesn't already specify a timezone, append 'Z' to force UTC parsing
    const hasTimezone = utcString.endsWith('Z') || /[+-]\d{2}:?\d{2}$/.test(utcString);
    
    const date = new Date(hasTimezone ? utcString : `${utcString}Z`);
    
    return date.toLocaleString();
}