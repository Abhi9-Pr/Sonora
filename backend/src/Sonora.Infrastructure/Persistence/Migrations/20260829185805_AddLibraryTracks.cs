using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sonora.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLibraryTracks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "library_tracks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    track_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_tracks", x => x.id);
                    table.ForeignKey(
                        name: "FK_library_tracks_tracks_track_id",
                        column: x => x.track_id,
                        principalTable: "tracks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_library_tracks_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_playlist_items_playlist_id_position",
                table: "playlist_items",
                columns: new[] { "playlist_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_tracks_track_id",
                table: "library_tracks",
                column: "track_id");

            migrationBuilder.CreateIndex(
                name: "IX_library_tracks_user_id_added_at_id",
                table: "library_tracks",
                columns: new[] { "user_id", "added_at", "id" });

            migrationBuilder.CreateIndex(
                name: "IX_library_tracks_user_id_track_id",
                table: "library_tracks",
                columns: new[] { "user_id", "track_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "library_tracks");

            migrationBuilder.DropIndex(
                name: "IX_playlist_items_playlist_id_position",
                table: "playlist_items");
        }
    }
}
