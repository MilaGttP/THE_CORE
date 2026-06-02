# THE_CORE

graph TD
    %% Стилизация для современного вида
    classDef startEnd fill:#2ecc71,stroke:#27ae60,stroke-width:2px,color:#fff;
    classDef step fill:#3498db,stroke:#2980b9,stroke-width:2px,color:#fff;
    classDef choice fill:#f1c40f,stroke:#f39c12,stroke-width:2px,color:#000;
    classDef ai fill:#9b59b6,stroke:#8e44ad,stroke-width:2px,color:#fff;

    Start([Старт: Бажання увійти в IT у 2026]) --> Step1[1. Вибір домену та ролі]
    class Start startEnd;
    class Step1 step;

    Step1 --> Choice1{Що ближче?}
    class Choice1 choice;
    
    Choice1 -->|Код та Логіка| Tech[Розробка: Web, Mobile, QA Automation, DevOps]
    Choice1 -->|Дані та ШІ| Data[AI/Data: Prompt Eng, Data Sci, AI Integration]
    Choice1 -->|Менеджмент та Візуал| Management[No-Code, UI/UX, PM, BA]
    class Tech,Data,Management step;

    Tech & Data & Management --> Step2[2. Базовий технологічний стек]
    class Step2 step;

    Step2 --> Step3[3. ШІ-грамотність: Обов'язковий крок 2026]
    class Step3 ai;
    
    Step3 --> AI_Skills[Освоєння AI-асистентів: Copilot, Cursor, ChatGPT, Claude <br> Навичка: Prompt Engineering та рефакторинг згенерованого коду]
    class AI_Skills ai;

    AI_Skills --> Step4[4. Практика та Створення портфоліо]
    class Step4 step;

    Step4 --> Portfolio[Створення 2-3 реальних проєктів з ШІ-парою <br> Контрибуція у Open Source <br> Командна робота на хакатонах]
    class Portfolio step;

    Portfolio --> Step5[5. Робота з м'якими навичками Soft Skills]
    class Step5 step;

    Step5 --> Soft[Англійська мова B2+ <br> Критичне мислення <br> Навичка швидко вчитися та адаптуватися]
    class Soft step;

    Soft --> Step6[6. Вихід на ринок праці]
    class Step6 step;

    Step6 --> Job[Оптимізація LinkedIn за допомогою ШІ <br> Нетворкінг та менторство <br> Подача на вакансії: Intern/Junior/AI-Operator]
    class Job step;

    Job --> Finish([Перший Оффер!])
    class Finish startEnd;
