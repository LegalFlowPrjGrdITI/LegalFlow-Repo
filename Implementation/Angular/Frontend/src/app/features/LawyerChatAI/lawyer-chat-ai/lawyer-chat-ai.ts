import {
  ChangeDetectorRef,
  Component,
  effect,
  ElementRef,
  inject,
  OnInit,
  signal,
  ViewChild,
} from '@angular/core';
import { MarkdownComponent } from 'ngx-markdown';

import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state';
import { ChatLaywerAiSideBar } from '../chat-laywer-ai-side-bar/chat-laywer-ai-side-bar';
import { ConversationMessageLawyerIdDTO } from '../Models/conversation-messages.model';
import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { LawyerChatAIService } from '../services/lawyer-chat-aiservice';

import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageRole } from '../enums/message-role-chatAI.enum';
import { MessageType } from '../enums/message-type-chatAI.enum';
import { ChatLawyerAIRequestDTO } from '../Models/chat-request';

@Component({
  selector: 'app-lawyer-chat-ai',
  standalone: true,
  imports: [    MarkdownComponent, ChatLaywerAiSideBar, CommonModule, EmptyStateComponent, ReactiveFormsModule],
  templateUrl: './lawyer-chat-ai.html',
  styleUrl: './lawyer-chat-ai.css',
})
export class LawyerChatAI implements OnInit {
  private readonly _lawyerChatAIService = inject(LawyerChatAIService);
  private cdr = inject(ChangeDetectorRef);
  allConversations = signal<ConversationLawyerChatAIDTO[]>([]);
  allConversationMessages = signal<ConversationMessageLawyerIdDTO[]>([]);
  isSidebarOpen = signal<boolean>(false); 
  isloading = signal<boolean>(false);

  @ViewChild('messagesContainer')
  private messagesContainer!: ElementRef<HTMLDivElement>;

  selectedConversationId = '';

  quickSuggestions: string[] = [
    'ما هي حقوق الموظف في حالة الفصل التعسفي؟',
    'كيف أحمي حقوقي الفكرية لمنتج جديد؟',
    'ما هي شروط صحة عقد البيع؟',
    'كيف أتعامل مع نزاع تجاري؟',
  ];

  tips: string[] = [
    'كن محدداً في أسئلتك للحصول على إجابة أدق.',
    'أرفق المستندات القانونية عند الحاجة.',
    'اطرح سؤالاً واحداً في كل مرة.',
    'اذكر جميع التفاصيل المهمة.',
  ];

  summary =
    'في حالة فسخ عقد الإيجار من قبل المالك، تحمي القوانين المستأجر من الفسخ التعسفي وتضمن له حق الإشعار المسبق والتعويض المناسب إذا تم الفسخ دون سبب قانوني.';

  legalBasis =
    'المادة 563 من القانون المدني: لا يجوز للمؤجر فسخ عقد الإيجار إلا في الحالات التي يحددها القانون مع إشعار المستأجر قبل مدة كافية.';

  steps: string[] = [
    'مراجعة عقد الإيجار والتأكد من صحة أسباب الفسخ.',
    'التحقق من استلام إشعار قانوني قبل الإخلاء.',
    'طلب التعويض عند وجود ضرر ناتج عن الفسخ.',
    'استشارة محامٍ إذا تعذر الوصول إلى اتفاق.',
  ];

  warning =
    'هذه المعلومات للإرشاد العام فقط ولا تُعد استشارة قانونية رسمية. يُنصح بمراجعة محامٍ مختص لتقييم حالتك القانونية.';

  questionForm!: FormGroup;
  constructor(private fb: FormBuilder) {
    effect(() => {
      // Depend on the signal
      this.allConversationMessages();
      this.forceScorll();
    });
  }

  ngOnInit(): void {
    this.buildForm();
    this.getAllConversation();
  }

  buildForm(): void {
    this.questionForm = this.fb.group({
      // fb.control(initialValue, validators)
      question: ['', [Validators.minLength(2)]],
    });
  }
  get questionInput() {
    return this.questionForm.get('question')!;
  }

  get canSend(): boolean {
    const question = this.questionInput.value?.trim();

    return !!question || !!this.selectedFile;
  }

  // ------------------------ sendQuestion
  sendQuestion(): void {
    const text = this.questionInput.value?.trim();

    if ((!text && !this.selectedFile) || this.isloading()) {
      return;
    }
    this.isloading.set(true);

    const request: ChatLawyerAIRequestDTO = {
      conversationId: this.selectedConversationId,
      question: text,
    };

    // User message
    const userMessage: ConversationMessageLawyerIdDTO = {
      id: crypto.randomUUID(),
      role: MessageRole.User,
      content: text,
      filePath: '',
      type: this.selectedFile ? MessageType.File : MessageType.Text,
      createdAt: new Date().toISOString(),
    };

    // AI placeholder (typing)
    const typingMessage: ConversationMessageLawyerIdDTO = {
      id: crypto.randomUUID(),
      role: MessageRole.Assistant,
      content: '',
      filePath: '',
      type: MessageType.Text,
      createdAt: new Date().toISOString(),
      isTyping: true,
    };

    // Show both immediately
    this.allConversationMessages.update((messages) => [...messages, userMessage, typingMessage]);

    // this.forceScorll();

    // Clear input immediately
    this.questionForm.reset();

    const formData = new FormData();

    if (this.selectedFile) {
      formData.append('file', this.selectedFile);
      this.selectedFile = null;
    }
    if (this.selectedConversationId) {
      formData.append('conversationId', this.selectedConversationId);
    }
    if (text?.trim()) {
      formData.append('question', text.trim());
    }
    // console.log('formdata : ', [...formData.entries()]);

    this._lawyerChatAIService.askQuestion(formData).subscribe({
      next: (res) => {
        console.log('res : ', res);

        this.allConversationMessages.update((messages) =>
          messages.map((message) =>
            message.id === typingMessage.id
              ? {
                  ...message,
                  content: res.data.answer,
                  isTyping: false,
                }
              : message,
          ),
        );

        //update last message
        this.allConversations.update((conversations) =>
          conversations.map((conversation) =>
            conversation.id === this.selectedConversationId
              ? {
                  ...conversation,
                  title: conversation.title === '' ? text : '',
                  lastMessage: res.data.answer,
                  lastMessageAt: new Date().toISOString(),
                }
              : conversation,
          ),
        );

        // this.forceScorll();

        this.isloading.set(false);
      },
      error: (err) => {
        // Remove typing message if request fails
        //update last message
        this.allConversationMessages.update((messages) =>
          messages.map((message) =>
            message.id === typingMessage.id
              ? {
                  ...message,
                  content: err.message,
                  isTyping: false,
                }
              : message,
          ),
        );

        console.log('Error :', err);
        this.isloading.set(false);
        // console.error('Error :', err);
      },
    });
  }

  // ------------------ scorll to bottom after add message
  private forceScorll() {
    this.cdr.detectChanges();

    requestAnimationFrame(() => {
      this.scrollToBottom();
    });
  }
  private scrollToBottom(): void {
    const container = this.messagesContainer?.nativeElement;

    if (!container) return;

    console.log({
      scrollTop: container.scrollTop,
      scrollHeight: container.scrollHeight,
      clientHeight: container.clientHeight,
    });

    container.scrollTop = container.scrollHeight;
  }

  getAllConversation() {
    this._lawyerChatAIService.getAllConversations().subscribe({
      next: (res) => {
        this.allConversations.set(res.data);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  // ------------------ startNewConversation
  startNewConversation() {
    this._lawyerChatAIService.startNewConversation().subscribe({
      next: (res) => {
        this.allConversations.update((conversations) => [res.data, ...conversations]);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  // ------------------ Delete Conversation
  deleteConversation(id: string): void {
    this._lawyerChatAIService.deleteConversation(id).subscribe({
      next: () => {
        this.allConversations.update((conversations) =>
          conversations.filter((conversation) => conversation.id !== id),
        );

        if (this.selectedConversationId === id) {
          this.selectedConversationId = '';
          this.allConversationMessages.set([]);
        }
      },
      error: (err) => {
        console.error(err);
      },
    });
  }
  // ------------------ useSuggestion

  useSuggestion(text: string): void {}

  // ------------------ newChat
  newChat(): void {
    // this.messages = [
    //   {
    //     sender: 'ai',
    //     text: 'مرحباً، أنا مساعدك القانوني الذكي. كيف يمكنني مساعدتك اليوم؟',
    //   },
    // ];
    // this.message = '';
  }

  onConversationSelected(conversationId: string): void {
    console.log(conversationId);

    // Save it
    this.selectedConversationId = conversationId;

    // Or load messages
    this.loadMessages(conversationId);
  }

  loadMessages(conversationId: string) {
    this._lawyerChatAIService.getAllConversationMessages(conversationId).subscribe({
      next: (res) => {
        this.allConversationMessages.set(res.data);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  getFileName(path: string): string {
    return path.split('/').pop() ?? path;
  }

  openFile(path: string): void {
    const url = `https://localhost:7081/${path}`;
    window.open(url, '_blank');
  }

  // ------------------------- choose file to send in chat
  selectedFile: File | null = null;

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  removeFile(): void {
    this.selectedFile = null;
  }
}
