# Сборка APK через GitHub Actions (без локального компьютера)

Этот проект содержит Unity-основу прототипа JOHN & ALICE и workflow для облачной сборки Android APK.

## Важно
- Это не готовый APK: файл создаётся только после успешного запуска облачной сборки.
- Для Unity-сборки нужен действующий Unity Personal/Pro license. GitHub Actions не отменяет лицензионные требования Unity.
- В архиве пока прототип: простая тестовая площадка и примитивные объекты, не полноценная GTA-подобная игра.

## Что делает workflow
Файл `.github/workflows/android-apk.yml` запускает Unity 2022.3.62f1, собирает ARM64 APK и публикует его как GitHub Actions artifact.

## Настройка
1. Создать репозиторий GitHub и загрузить в него ВСЁ содержимое этой папки (не сам ZIP как один файл).
2. Получить Unity license file для своего аккаунта Unity.
3. В GitHub открыть Settings → Secrets and variables → Actions → New repository secret.
4. Имя секрета: `UNITY_LICENSE`; значение — полное содержимое Unity license file.
5. Открыть вкладку Actions → Build Android APK → Run workflow.
6. Дождаться зелёного успешного завершения. Внизу страницы запуска скачать artifact `JOHN-AND-ALICE-APK` — внутри будет `JohnAlice.apk`.

Если Unity лицензия не настроена или не подходит для облачного runner, сборка завершится ошибкой; тогда нужно отдельно решить активацию Unity.
