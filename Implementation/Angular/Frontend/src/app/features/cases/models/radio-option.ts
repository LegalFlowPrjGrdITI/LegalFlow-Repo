export interface RadioOption {

  value: string | number | boolean;

  label: string;

}


export let riskLevels: RadioOption[] = [

  {
    value: 'منخفض',
    label: 'منخفض'
  },
  {
    value: 'متوسط',
    label: 'متوسط'
  },
  {
    value: 'عالي',
    label: 'عالي'
  }

];