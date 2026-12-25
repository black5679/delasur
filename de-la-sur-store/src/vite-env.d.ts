/// <reference types="vite/client" />

type IzipayResult = { code: string; messageUser?: string; payloadHttp: string; signature: string; transactionId: string };
type IzipayCheckout = { LoadForm(options: { authorization: string; keyRSA: string; callbackResponse: (response: IzipayResult) => void }): void };
declare const Izipay: new (options: { config: Record<string, unknown> }) => IzipayCheckout;
