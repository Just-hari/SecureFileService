import sqlite3
from pathlib import Path


def main() -> None:
    db_path = Path("securefileservice.db")

    if not db_path.exists():
        print(f"Database not found: {db_path.resolve()}")
        return

    conn = sqlite3.connect(db_path)
    conn.row_factory = sqlite3.Row
    cur = conn.cursor()

    tables = [
        row[0]
        for row in cur.execute(
            "SELECT name FROM sqlite_master "
            "WHERE type='table' AND name NOT LIKE 'sqlite_%' "
            "ORDER BY name"
        )
    ]

    print(f"Database: {db_path.resolve()}")
    print(f"Tables: {', '.join(tables) if tables else '(none)'}")

    for table in tables:
        print(f"\n=== {table} ===")
        rows = [dict(row) for row in cur.execute(f'SELECT * FROM "{table}"')]

        if not rows:
            print("(no rows)")
            continue

        for row in rows:
            print(row)

    conn.close()


if __name__ == "__main__":
    main()
