import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

interface CaseItem {
  id: string;
  title: string;
  court: string;
  status: 'active' | 'pending' | 'closed';
  statusLabel: string;
  nextHearing: string;
}

interface DocumentItem {
  name: string;
  type: string;
  uploadDate: string;
  size: string;
}

interface ActivityItem {
  title: string;
  timeAgo: string;
  type: 'upload' | 'update' | 'case' | 'message';
}

@Component({
  selector: 'app-client-profile',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './client-profile.html',
  styleUrls: ['./client-profile.css']
})
export class ClientProfile {
  // Client Data
  client = {
    name: 'محمد أحمد علي',
    id: 'CL-1024',
    status: 'نشط',
    joinedDate: 'يناير 2026',
    registrationDate: '10 يناير 2026',
    lastActive: 'منذ 10 دقائق',
    phone: '01012345678',
    email: 'mohamed@example.com',
    address: 'القاهرة، مصر',
    dob: '15 يناير 1995',
    type: 'فرد',
    totalCases: 4,
    activeCasesCount: 2,
    totalDocuments: 12
  };

  // Assigned Lawyer Data
  assignedLawyer = {
    name: 'أحمد محمود',
    role: 'محامي متخصص في القضايا المدنية',
    isOnline: true,
    avatar: 'https://images.unsplash.com/photo-1560250097-0b93528c311a?auto=format&fit=crop&q=80&w=256'
  };

  // Summary Cards
  summaryCards = [
    { label: 'رقم الهاتف', value: '01012345678', type: 'phone' },
    { label: 'البريد الإلكتروني', value: 'mohamed@example.com', type: 'email' },
    { label: 'عدد القضايا', value: '4', type: 'cases' },
    { label: 'القضايا النشطة', value: '2', type: 'activeCases' }
  ];

  // Cases List
  cases: CaseItem[] = [
    {
      id: '#CASE-1024',
      title: 'نزاع على عقد إيجار',
      court: 'محكمة القاهرة',
      status: 'active',
      statusLabel: 'نشطة',
      nextHearing: '25 أغسطس 2026'
    },
    {
      id: '#CASE-1011',
      title: 'دعوى تحصيل مستحقات',
      court: 'محكمة الجيزة الابتدائي',
      status: 'pending',
      statusLabel: 'معلقة',
      nextHearing: '02 سبتمبر 2026'
    },
    {
      id: '#CASE-0982',
      title: 'إثبات ملكية عقار',
      court: 'محكمة استئناف القاهرة',
      status: 'closed',
      statusLabel: 'مغلقة',
      nextHearing: '-'
    }
  ];

  // Documents List
  documents: DocumentItem[] = [
    {
      name: 'عقد الإيجار.pdf',
      type: 'عقد',
      uploadDate: '10 أغسطس 2026',
      size: '2.4 MB'
    },
    {
      name: 'بطاقة الرقم القومي.pdf',
      type: 'هوية',
      uploadDate: '08 أغسطس 2026',
      size: '1.2 MB'
    },
    {
      name: 'صحيفة الدعوى.pdf',
      type: 'قضائي',
      uploadDate: '01 أغسطس 2026',
      size: '3.8 MB'
    }
  ];

  // Timeline Activities
  activities: ActivityItem[] = [
    {
      title: 'تم رفع مستند جديد',
      timeAgo: 'منذ 10 دقائق',
      type: 'upload'
    },
    {
      title: 'تم تحديث بيانات العميل',
      timeAgo: 'منذ ساعتين',
      type: 'update'
    },
    {
      title: 'تم إنشاء قضية جديدة',
      timeAgo: 'أمس',
      type: 'case'
    },
    {
      title: 'تم إرسال رسالة إلى المحامي',
      timeAgo: 'منذ يومين',
      type: 'message'
    }
  ];
}