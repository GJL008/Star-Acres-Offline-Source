# Star Acres Offline · Android ARM64

Публичная копия кода неофициального порта Star Acres 2.0.1 для проверки. Игра сохраняет ферму на устройстве. В проверенном APK нет запрошенных разрешений Android, включая доступ к интернету. Владелец сборки подтвердил запуск на телефоне.

## Где смотреть

| Что проверить | Файлы |
| --- | --- |
| Разрешения и отключение облачной копии | [LauncherManifest.xml](Assets/Plugins/Android/LauncherManifest.xml) |
| Запуск и отключение запросов API | [BootController](Assets/Scripts/Assembly-CSharp/BootController.cs), [HTTPRequest2](Assets/Scripts/Assembly-CSharp/HTTPRequest2.cs#L80-L102) |
| Автосохранение и восстановление | [AutoSave](Assets/Scripts/Assembly-CSharp/AutoSave.cs), [SaveDataManager](Assets/Scripts/Assembly-CSharp/SaveDataManager.cs), [GameController](Assets/Scripts/Assembly-CSharp/GameController.cs#L1887-L1950) |
| Уровни, грядки и заказы | [PlayerController](Assets/Scripts/Assembly-CSharp/PlayerController.cs), [FieldManager](Assets/Scripts/Assembly-CSharp/FieldManager.cs), [ShopOrderManager](Assets/Scripts/Assembly-CSharp/ShopOrderManager.cs) |
| Параметры сборки Unity 6000.3.28f1 | [BuildStarAcres](Assets/Editor/BuildStarAcres.cs), [ProjectSettings](ProjectSettings) |

## Как проверить свой APK

Для Windows нужны PowerShell, JDK и Android SDK Build Tools. Следующая команда читает файл без установки и запуска игры. Замени пути на свои.

```powershell
.\Tools\Verify-Apk.ps1 -Apk .\Star-Acres-Offline-arm64.apk -BuildTools 'D:\Android\Sdk\build-tools\36.0.0'
```

Скрипт сверяет SHA-256, подпись, идентификатор пакета и список разрешений. Для самостоятельной проверки достаточно команд `Get-FileHash`, `apksigner verify --verbose --print-certs` и `aapt dump permissions`.

| Проверка | Значение |
| --- | --- |
| Версия | 2.0.1 (38), ARM64, min SDK 25, target SDK 36 |
| Пакет | `jp.colopl.nyankous.offline` |
| Размер | 46 389 788 байт |
| SHA-256 APK | `5c4b63bfc12388af3d9f6994376ffca5b58142d44683ad7de66b1581d73b4cf4` |
| SHA-256 сертификата подписи | `a21c785f6344dc018a2121dea59242f802029ed6faa490bc17211bdeb5ad7830` |

## Состав публикации

Выложены все 1 489 файлов C# из проекта, 18 шейдеров, два XML, настройки Unity и [генератор замещающих иконок](Tools/OfflineIcons.cs). Основой послужил восстановленный из APK код. В публичной копии скрыты значения пяти старых констант в [AES.cs](Assets/Scripts/Assembly-CSharp/AES.cs), [Encryption.cs](Assets/Scripts/Assembly-CSharp/Encryption.cs) и [IOSFacebook.cs](Assets/Scripts/Assembly-CSharp/Facebook/IOSFacebook.cs). Остальной опубликованный код проекта сверен с локальной копией. В исходниках остались старые сетевые классы, внешние ссылки и интеграции социальных сетей.

Сцены, игровые ресурсы и готовые сторонние DLL в открытый репозиторий не включены. [Список и SHA-256 этих файлов](Audit/omitted-assets.sha256) позволяет сверить собственную копию. Без них собрать игру из этого репозитория нельзя. Ключ подписи и APK здесь не распространяются.

Совпадение SHA-256 подтверждает идентичность файла проверенной сборке. Оно само по себе не доказывает безопасность программы или её точное соответствие опубликованному коду.

На эмуляторе Android 17 при отключённых Wi-Fi и мобильной сети проверены первые три уровня, покупки и восстановление фермы после перезапуска. Поздние уровни полностью не проверялись. Часть иконок заменена заглушками.

Права на материалы оригинальной игры принадлежат их правообладателям.

