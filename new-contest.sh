#!/bin/bash

set -e

# コンテスト名を入力
read -r -p "コンテスト名を入力してください: " contest

# 問題数を入力
read -r -p "問題数を入力してください: " count

# コンテスト名の入力チェック
if [[ ! "$contest" =~ ^[a-zA-Z0-9_-]+$ ]]; then
    echo "Error: コンテスト名が不正です。"
    exit 1
fi

# 問題数の入力チェック
if [[ ! "$count" =~ ^[1-9][0-9]*$ ]] || (( count > 10 )); then
    echo "Error: 問題数は1〜10で指定してください。"
    exit 1
fi

# 同名フォルダが存在する場合は中止
if [ -e "$contest" ]; then
    echo "Error: $contest は既に存在します。"
    exit 1
fi

# コンテスト用フォルダを作成
mkdir "$contest"

# ソリューションを作成
dotnet new sln \
    --name "$contest" \
    --output "$contest" \
    --format sln

# A〜Jの問題名
letters=(A B C D E F G H I J)

# 問題数分のプロジェクトを作成
for ((i=0; i<count; i++)); do
    problem="${letters[$i]}"
    project_dir="$contest/$problem"

    echo "Creating $problem project..."

    dotnet new console \
        --name "$problem" \
        --output "$project_dir" \
        --use-program-main

    # ImplicitUsingsを無効化し、必要なusingを自分で記述する
    sed -i '' 's/<ImplicitUsings>enable<\/ImplicitUsings>/<ImplicitUsings>disable<\/ImplicitUsings>/' "$project_dir/$problem.csproj"

    dotnet sln "$contest/$contest.sln" \
        add "$project_dir/$problem.csproj"

    # テスト実行スクリプトを作成
    cat > "$project_dir/test.sh" <<'EOF'
#!/bin/bash

set -e

oj test -c "dotnet run"
EOF

    # テストスクリプトに実行権限を付与
    chmod +x "$project_dir/test.sh"
done

echo "Complete! $contest"
