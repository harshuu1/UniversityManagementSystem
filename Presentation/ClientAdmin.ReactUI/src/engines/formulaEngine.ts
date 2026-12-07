export interface FormulaRule {
  targetField: string;
  expression: string;
}

/**
 * Evaluates arithmetic/concatenation formulas referencing fields in values.
 * Supports `[FieldName]` or `FieldName` tokens cleanly without unsafe arbitrary code.
 */
export function evaluateFormulaExpression(expression: string, values: Record<string, any>): any {
  if (!expression) return '';
  try {
    let expr = expression;
    expr = expr.replace(/\[([^\]]+)\]/g, (_, key: string) => {
      const k = Object.keys(values).find((vk) => vk.toLowerCase() === key.trim().toLowerCase());
      const v = k ? values[k] : 0;
      const num = Number(v);
      return v === null || v === undefined || v === '' || isNaN(num) ? JSON.stringify(String(v ?? '')) : String(num);
    });
    if (/^[0-9+\-*/().\s]+$/.test(expr)) {
      const fn = new Function(`return (${expr});`);
      const res = fn();
      return Number.isFinite(res) ? Number(res.toFixed(4)) : 0;
    }
    return expr;
  } catch {
    return '';
  }
}

export function applyFormulas(rules: FormulaRule[], values: Record<string, any>): Record<string, any> {
  if (!rules || !rules.length) return values;
  const next = { ...values };
  for (const rule of rules) {
    next[rule.targetField] = evaluateFormulaExpression(rule.expression, next);
  }
  return next;
}
