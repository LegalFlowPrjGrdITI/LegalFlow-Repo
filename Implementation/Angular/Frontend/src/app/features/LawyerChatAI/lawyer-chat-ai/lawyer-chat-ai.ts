import {
  afterNextRender,
  Component,
  effect,
  ElementRef,
  inject,
  OnInit,
  signal,
  ViewChild,
} from '@angular/core';

import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state';
import { ChatLaywerAiSideBar } from '../chat-laywer-ai-side-bar/chat-laywer-ai-side-bar';
import { ConversationMessageLawyerIdDTO } from '../Models/conversation-messages.model';
import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { LawyerChatAIService } from '../services/lawyer-chat-aiservice';

import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageRole } from '../enums/message-role-chatAI.enum';
import { ChatLawyerAIRequestDTO } from '../Models/chat-request';

@Component({
  selector: 'app-lawyer-chat-ai',
  standalone: true,
  imports: [ChatLaywerAiSideBar, EmptyStateComponent, ReactiveFormsModule],
  templateUrl: './lawyer-chat-ai.html',
  styleUrl: './lawyer-chat-ai.css',
})
export class LawyerChatAI implements OnInit {
  private readonly _lawyerChatAIService = inject(LawyerChatAIService);

  allConversations = signal<ConversationLawyerChatAIDTO[]>([]);
  allConversationMessages = signal<ConversationMessageLawyerIdDTO[]>([]);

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

      // Wait until Angular finishes rendering
      // afterNextRender(() => {
        this.scrollToBottom();
      // });
    });
  }

  ngOnInit(): void {
    this.buildForm();
  }

  buildForm(): void {
    this.questionForm = this.fb.group({
      // fb.control(initialValue, validators)
      question: ['', [Validators.required, Validators.minLength(2)]],
    });
  }
  get questionInput() {
    return this.questionForm.get('question')!;
  }

  // ------------------------ sendQuestion
  sendQuestion(): void {
    const text = this.questionInput.value?.trim();

    if (!text || this.isloading()) return;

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
      createdAt: new Date().toISOString(),
    };

    // AI placeholder (typing)
    const typingMessage: ConversationMessageLawyerIdDTO = {
      id: crypto.randomUUID(),
      role: MessageRole.Assistant,
      content: '',
      createdAt: new Date().toISOString(),
      isTyping: true,
    };

    // Show both immediately
    this.allConversationMessages.update((messages) => [...messages, userMessage, typingMessage]);

    // Clear input immediately
    this.questionForm.reset();

    this._lawyerChatAIService.askQuestion(request).subscribe({
      next: (res) => {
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
        this.isloading.set(false);
      },
      error: (err) => {
        // Remove typing message if request fails
        this.allConversationMessages.update((messages) =>
          messages.filter((message) => message.id !== typingMessage.id),
        );

        this.isloading.set(false);
        console.error(err);
      },
    });
  }

  // ------------------ scorll to bottom after add message
  private scrollToBottom(): void {
    const container = this.messagesContainer?.nativeElement;

    if (!container) return;

    container.scrollTo({
      top: container.scrollHeight,
      behavior: 'smooth',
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
}
