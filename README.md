# THE_CORE

```mermaid
graph TD
    %% Специфічні стилі для блоків
    classDef startEnd fill:#2ecc71,stroke:#27ae60,stroke-width:2px,color:#fff;
    classDef step fill:#3498db,stroke:#2980b9,stroke-width:2px,color:#fff;
    classDef choice fill:#f1c40f,stroke:#f39c12,stroke-width:2px,color:#000;
    classDef ai fill:#9b59b6,stroke:#8e44ad,stroke-width:2px,color:#fff;

    %% Логіка алгоритму
    Start([Старт: Бажання увійти в IT у 2026]) --> Step1[1. Вибір домену та ролі]
    Step1 --> Choice1{Що ближче?}
    
    Choice1 -->|Код та Логіка| Tech[Розробка: Web, Mobile, QA Automation, DevOps]
    Choice1 -->|Дані та ШІ| Data[AI/Data: Prompt Eng, Data Sci, AI Integration]
    Choice1 -->|Менеджмент та Візуал| Management[No-Code, UI/UX, PM, BA]

    Tech --> Step2[2. Базовий технологічний стек]
    Data --> Step2
    Management --> Step2

    Step2 --> Step3[3. ШІ-грамотність: Обов'язковий крок 2026]
    Step3 --> AI_Skills[Освоєння AI-асистентів: Copilot, Cursor, ChatGPT, Claude <br> Навичка: Prompt Engineering та рефакторинг коду]

    AI_Skills --> Step4[4. Практика та Створення портфоліо]
    Step4 --> Portfolio[Створення 2-3 реальних проєктів з ШІ-парою <br> Контрибуція у Open Source <br> Командна робота на хакатонах]

    Portfolio --> Step5[5. Робота з м'якими навичками Soft Skills]
    Step5 --> Soft[Англійська мова B2+ <br> Критичне мислення <br> Навичка швидко вчитися та адаптуватися]

    Soft --> Step6[6. Вихід на ринок праці]
    Step6 --> Job[Оптимізація LinkedIn за допомогою ШІ <br> Нетворкінг та менторство <br> Подача на вакансії: Intern/Junior/AI-Operator]

    Job --> Finish([Перший Оффер!])

    %% Прив'язка стилів до конкретних елементів
    class Start,Finish startEnd;
    class Step1,Step2,Step4,Step5,Step6,Tech,Data,Management,Portfolio,Soft,Job step;
    class Choice1 choice;
    class Step3,AI_Skills ai;
