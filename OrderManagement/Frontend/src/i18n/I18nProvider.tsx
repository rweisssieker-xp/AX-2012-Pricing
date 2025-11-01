import React, { createContext, useContext, useMemo, useState } from 'react'

type Dict = Record<string, string>
const de: Dict = {
  'app.title': 'Order Management',
  'orders.new': 'Neuer Auftrag',
  'orders.total': 'Gesamt',
  'pricing.simulator': 'What-if Pricing Simulator',
  'nav.orders': 'Aufträge',
  'nav.pricing': 'Preiskalkulation',
  'nav.dashboard': 'Dashboard',
  'nav.admin': 'Administration',
}
const en: Dict = {
  'app.title': 'Order Management',
  'orders.new': 'New Order',
  'orders.total': 'Total',
  'pricing.simulator': 'What-if Pricing Simulator',
  'nav.orders': 'Orders',
  'nav.pricing': 'Pricing',
  'nav.dashboard': 'Dashboard',
  'nav.admin': 'Admin',
}

type Lang = 'de' | 'en'

const I18nCtx = createContext<{ lang: Lang; setLang: (l: Lang) => void; t: (k: string) => string; formatCurrency: (v: number, currency?: string) => string } | null>(null)

export function I18nProvider({ children }: { children: React.ReactNode }) {
  const [lang, setLang] = useState<Lang>('de')
  const dict = lang === 'de' ? de : en
  const value = useMemo(() => ({
    lang,
    setLang,
    t: (k: string) => dict[k] ?? k,
    formatCurrency: (v: number, currency = 'EUR') => new Intl.NumberFormat(lang, { style: 'currency', currency }).format(v)
  }), [lang])
  return <I18nCtx.Provider value={value}>{children}</I18nCtx.Provider>
}

export function useI18n() {
  const ctx = useContext(I18nCtx)
  if (!ctx) throw new Error('I18nProvider missing')
  return ctx
}

export function LanguageSwitch() {
  const { lang, setLang } = useI18n()
  return (
    <select value={lang} onChange={e => setLang(e.target.value as Lang)} aria-label="language-select">
      <option value="de">DE</option>
      <option value="en">EN</option>
    </select>
  )
}


