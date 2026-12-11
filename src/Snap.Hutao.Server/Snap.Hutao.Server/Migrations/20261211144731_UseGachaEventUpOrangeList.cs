// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snap.Hutao.Server.Model.Migrations;

/// <inheritdoc />
public partial class UseGachaEventUpOrangeList : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UpOrangeItem1",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem10",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem11",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem12",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem13",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem14",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem15",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem16",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem17",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem2",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem3",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem4",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem5",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem6",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem7",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem8",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpOrangeItem9",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpPurpleItem1",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpPurpleItem2",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpPurpleItem3",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpPurpleItem4",
            table: "gacha_events");

        migrationBuilder.DropColumn(
            name: "UpPurpleItem5",
            table: "gacha_events");

        migrationBuilder.AddColumn<string>(
            name: "UpOrangeList",
            table: "gacha_events",
            type: "json",
            nullable: false,
            defaultValue: "[]");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UpOrangeList",
            table: "gacha_events");

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem1",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem10",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem11",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem12",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem13",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem14",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem15",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem16",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem17",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem2",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem3",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem4",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem5",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem6",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem7",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem8",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpOrangeItem9",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpPurpleItem1",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpPurpleItem2",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpPurpleItem3",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpPurpleItem4",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.AddColumn<uint>(
            name: "UpPurpleItem5",
            table: "gacha_events",
            type: "int unsigned",
            nullable: false,
            defaultValue: 0u);
    }
}
