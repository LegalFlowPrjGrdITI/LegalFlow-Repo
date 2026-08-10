export interface SelectOption {
  value: string|number;
  label: string;
}

export let caseTypes: SelectOption[] = [
  { value: 'عقاري', label: 'عقاري' },
  { value: 'تجاري', label: 'تجاري' },
  { value: 'جنائي', label: 'جنائي' }
];

export let statuses: SelectOption[] = [
  { value: 1, label: 'جديدة' },
  { value: 2, label: 'قيد التنفيذ' },
  { value: 3, label: 'معلقة' }
];