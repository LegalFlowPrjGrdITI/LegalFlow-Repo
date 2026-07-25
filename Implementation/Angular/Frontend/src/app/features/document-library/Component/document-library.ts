import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';


interface DocumentCard {
  title: string;
  typeLabel: string;
  owner: string;
  date: string;
  size: string;
  iconType: 'pdf' | 'word' | 'image';
  iconClass: string;
  labelClass: string;
}

@Component({
  selector: 'app-document-library',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './document-library.html',
  styleUrl: './document-library.css',
})
export class DocumentLibrary {
  viewMode: 'grid' | 'list' = 'grid';
  selectedType: string = 'all';
  selectedDate: string = 'newest';

  topSummary = {
    totalDocuments: 248,
    usage: '2.3 GB من 10 GB',
    usagePercent: 23,
  };

  documentV2: DocumentCard[] = [
    {
      title: 'عقد الشراء - محمد أحمد.pdf',
      typeLabel: 'عقد',
      owner: 'قضية محمد أحمد',
      date: '15 مارس 2024',
      size: '2.3 MB',
      iconType: 'pdf',
      iconClass: 'document-icon--red',
      labelClass: 'type-chip--red',
    },
    {
      title: 'مذكرة دفاع.docx',
      typeLabel: 'مذكرة',
      owner: 'قضية فاطمة علي',
      date: '14 مارس 2024',
      size: '1.8 MB',
      iconType: 'word',
      iconClass: 'document-icon--blue',
      labelClass: 'type-chip--blue',
    },
    {
      title: 'صورة المحضر.jpg',
      typeLabel: 'صورة',
      owner: 'قضية عبدالله محمود',
      date: '13 مارس 2024',
      size: '5.2 MB',
      iconType: 'image',
      iconClass: 'document-icon--green',
      labelClass: 'type-chip--green',
    },
    {
      title: 'حكم المحكمة.pdf',
      typeLabel: 'حكم',
      owner: 'قضية أحمد سالم',
      date: '12 مارس 2024',
      size: '3.7 MB',
      iconType: 'pdf',
      iconClass: 'document-icon--red',
      labelClass: 'type-chip--red',
    },
    {
      title: 'مستند تجاري.docx',
      typeLabel: 'عقد',
      owner: 'قضية محمد',
      date: '11 مارس 2024',
      size: '1.5 MB',
      iconType: 'word',
      iconClass: 'document-icon--blue',
      labelClass: 'type-chip--blue',
    },
    {
      title: 'وثيقة القرار.pdf',
      typeLabel: 'وثيقة',
      owner: 'قضية خالد عيد',
      date: '10 مارس 2024',
      size: '2.1 MB',
      iconType: 'pdf',
      iconClass: 'document-icon--red',
      labelClass: 'type-chip--red',
    },
    {
      title: 'إيصالات عقد.png',
      typeLabel: 'صورة',
      owner: 'قضية توفيق',
      date: '9 مارس 2024',
      size: '4.3 MB',
      iconType: 'image',
      iconClass: 'document-icon--green',
      labelClass: 'type-chip--green',
    },
    {
      title: 'مذكرة استئناف.docx',
      typeLabel: 'مذكرة',
      owner: 'مذكرة',
      date: '8 مارس 2024',
      size: '2.8 MB',
      iconType: 'word',
      iconClass: 'document-icon--blue',
      labelClass: 'type-chip--blue',
    },
    {
      title: 'قرار المحكمة.pdf',
      typeLabel: 'قرار',
      owner: 'قضية باسم محمود',
      date: '7 مارس 2024',
      size: '1.9 MB',
      iconType: 'pdf',
      iconClass: 'document-icon--red',
      labelClass: 'type-chip--red',
    },
    {
      title: 'صورة الوثيقة.png',
      typeLabel: 'صورة',
      owner: 'قضية عبد الله',
      date: '6 مارس 2024',
      size: '6.1 MB',
      iconType: 'image',
      iconClass: 'document-icon--green',
      labelClass: 'type-chip--green',
    },
  ];

 documents: DocumentCard[]=this.documentV2;

onFileSelected(event: Event): void {
  const input = event.target as HTMLInputElement;

  if (input.files && input.files.length > 0) {
    const file = input.files[0];

    console.log(file);
  }
}


viewDocument(document: any): void {

 window.open(document.fileUrl, '_blank');

}


setViewMode(mode: 'grid' | 'list'): void {
  this.viewMode = mode;
}

downloadDocument(document: any): void {
  console.log('Download', document);
}

deleteDocument(document: any): void {
  const confirmed = confirm(`Delete ${document.owner} ${document.typeLabel}?`);

  if (!confirmed) return;

  console.log('Delete', document);
}


fileTypeFilter(event: Event): void {

  // console.log('Filter by file type:', this.selectedType);
  this.documents = this.selectedType === 'all' ? this.documentV2 : this.documentV2.filter(doc => {
    if (this.selectedType === 'pdf') {
      return doc.iconType === 'pdf';
    } else if (this.selectedType === 'word') {
      return doc.iconType === 'word';
    } else if (this.selectedType === 'image') {
      return doc.iconType === 'image';
    }
    return true;
  });
}



private parseArabicDate(date: string): number {

  const months: { [key: string]: number } = {
    'يناير': 0,
    'فبراير': 1,
    'مارس': 2,
    'أبريل': 3,
    'ابريل': 3,
    'مايو': 4,
    'يونيو': 5,
    'يوليو': 6,
    'أغسطس': 7,
    'اغسطس': 7,
    'سبتمبر': 8,
    'أكتوبر': 9,
    'اكتوبر': 9,
    'نوفمبر': 10,
    'ديسمبر': 11
  };

  const parts = date.trim().split(' ');

  if (parts.length !== 3) {
    return 0;
  }

  const day = Number(parts[0]);
  const month = months[parts[1]];
  const year = Number(parts[2]);

  return new Date(year, month, day).getTime();
}

fileDateFilter(): void {

  this.documents = [...this.documentV2].sort((a, b) => {

    switch (this.selectedDate) {

      case 'newest':
        return this.parseArabicDate(b.date) - this.parseArabicDate(a.date);

      case 'oldest':
        return this.parseArabicDate(a.date) - this.parseArabicDate(b.date);

      case 'largest':
        return parseFloat(b.size) - parseFloat(a.size);

      default:
        return 0;
    }

  });

}

filters = {
  pdf: false,
  word: false,
  image: false
};

caseFilters = {
  case1: false,
  case2: false,
  case3: false
};

onFileTypeChange(type: string, checked: boolean): void {
  console.log(`${type}: ${checked}`);

  if (checked) {

  } else {
    // Checkbox unchecked
  }

  this.filterDocuments();
}

onCaseChange(caseName: string, checked: boolean): void {
  console.log(`${caseName}: ${checked}`);

  this.filterDocuments();
}


filterDate: string = '';
filterDocuments(): void {

  this.documents = this.documentV2.filter(doc => {

    const fileMatch =
      (!this.filters.pdf && !this.filters.word && !this.filters.image) ||
      (this.filters.pdf && doc.iconType.toLowerCase() === 'pdf') ||
      (this.filters.word && doc.iconType.toLowerCase() === 'word') ||
      (this.filters.image && doc.iconType.toLowerCase() === 'image');

    const caseMatch =
      (!this.caseFilters.case1 &&
       !this.caseFilters.case2 &&
       !this.caseFilters.case3) ||
      (this.caseFilters.case1 && doc.owner === 'قضية محمد أحمد') ||
      (this.caseFilters.case2 && doc.owner === 'قضية فاطمة علي') ||
      (this.caseFilters.case3 && doc.owner === 'قضية عبدالله محمود');

       let dateMatch = true;

if (this.filterDate) {

  const docDate = new Date(this.parseArabicDate(doc.date));
  const selected = new Date(this.filterDate);

  dateMatch =
    docDate.getFullYear() === selected.getFullYear() &&
    docDate.getMonth() === selected.getMonth() &&
    docDate.getDate() === selected.getDate();
}

    return fileMatch && caseMatch && dateMatch;
  });

}

}
