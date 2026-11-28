# Облік пацієнтів ветеринарної клініки (WPF)

Курсова робота, тема №14: «Розробка програми для обліку пацієнтів ветеринарної клініки».

## Можливості
- **Власники**: додавання, редагування, видалення (каскадно з тваринами та прийомами), пошук.
- **Тварини**: кличка, вид, порода, стать, дата народження (вік рахується автоматично), вага, власник, примітки.
  Запис на прийом і перегляд історії прийомів вибраної тварини.
- **Прийоми**: дата й час, лікар, скарга, діагноз, лікування, вартість, оплата.
  Фільтри «Лише сьогодні» та «Лише неоплачені», позначка «Оплачено».
- **Статистика**: кількість клієнтів/тварин/прийомів, доходи і борги, розподіл за видами, лікарями, топ діагнозів.
- Сортування по кліку на заголовок стовпця, редагування подвійним кліком.
- Перевірка введених даних (обов'язкові поля, телефон, e-mail, числа, дати).
- Дані автоматично зберігаються у `%AppData%\VetClinic\data.json`; при першому запуску створюються демо-дані.
- Інтерфейс українською та англійською мовами, перемикач «Мова» у рядку стану (вибір запам'ятовується).

## Завантаження
Готову програму можна завантажити в розділі [Releases](https://github.com/muerrtte/kursovaVetClinic/releases/latest):
файл `VetClinic-win-x64.zip` → розпакувати → запустити `VetClinic.exe`. Встановлювати .NET не потрібно (Windows 10/11, x64).

## Запуск із вихідного коду
Потрібен **.NET 8 SDK** (https://dotnet.microsoft.com/download) або **Visual Studio 2022**
з робочим навантаженням «.NET desktop development».

- Visual Studio: відкрити `VetClinic.sln` → F5.
- Командний рядок:
  ```
  dotnet run --project VetClinic
  ```

## Структура (патерн MVVM)
```
VetClinic/
  Models/        Client, Pet, Visit — класи предметної області; Species, Sex — переліки (enum)
  Data/          ClinicData (контейнер і відновлення зв'язків), DataStore (JSON), SeedData (демо),
                 SettingsStore (налаштування), NumberParser (числа), LenientEnumConverter (JSON enum)
  ViewModels/    MainViewModel (логіка головного вікна), BaseViewModel, RelayCommand
  Services/      IDialogService, DialogService — відкриття вікон і повідомлень
  Views/         ClientWindow, PetWindow, VisitWindow — діалоги редагування
  Localization/  Loc, LocExtension, LanguageManager — локалізація інтерфейсу
  Converters/    EnumTextConverter, AgeConverter — відображення значень у таблицях
  Resources/     Strings.resx (англійська), Strings.uk.resx (українська)
  MainWindow     головне вікно з вкладками (прив'язки до MainViewModel)
```

У файлі даних зв'язки зберігаються лише через ідентифікатори (`Pet.ClientId`, `Visit.PetId`).
Після завантаження відновлюються посилання в обидва боки: `Pet.Client` ↔ `Client.Pets`, `Visit.Pet` ↔ `Pet.Visits`.
