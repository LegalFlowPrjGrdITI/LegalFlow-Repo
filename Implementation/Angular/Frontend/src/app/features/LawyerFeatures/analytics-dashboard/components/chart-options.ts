export const CHART_PALETTE = [
  '#173b63',
  '#16b9a5',
  '#f0ad00',
  '#dc3545',
  '#20b486',
  '#5c7bc4',
  '#c9a050',
  '#94a3b8',
];

export const CHART_TEXT_COLOR = '#6b7280';

export const CHART_FONT_FAMILY = "'Cairo', 'Tajawal', sans-serif";

export function chartTooltip(extra?: Record<string, unknown>): any {
  return {
    trigger: 'item',
    backgroundColor: '#ffffff',
    borderColor: '#e5e7eb',
    borderWidth: 1,
    textStyle: { color: '#1f2937', fontFamily: CHART_FONT_FAMILY },
    ...extra,
  };
}

export function chartAxisLabel(): any {
  return {
    color: CHART_TEXT_COLOR,
    fontFamily: CHART_FONT_FAMILY,
    fontSize: 12,
  };
}
